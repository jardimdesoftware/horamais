import { getToken } from 'next-auth/jwt';
import type { NextRequest } from 'next/server';

const HOP_BY_HOP_HEADERS = new Set([
  'connection',
  'keep-alive',
  'proxy-authenticate',
  'proxy-authorization',
  'te',
  'trailer',
  'transfer-encoding',
  'upgrade',
  'host'
]);

type RouteContext = {
  params: Promise<{
    path: string[];
  }>;
};

function resolveApiBaseUrl() {
  return (
    process.env.INTERNAL_API_URL ||
    process.env.NEXT_PUBLIC_API_URL ||
    'http://localhost:5000/api'
  ).replace(/\/$/, '');
}

function buildTargetUrl(path: string[], request: Request) {
  const sourceUrl = new URL(request.url);
  const realtime = path[0] === 'realtime';
  const base = realtime
    ? resolveApiBaseUrl().replace(/\/api$/, '')
    : resolveApiBaseUrl();
  const targetPath = realtime ? ['hubs', ...path.slice(1)] : path;
  const targetUrl = new URL(`${base}/${targetPath.join('/')}`);
  targetUrl.search = sourceUrl.search;
  return targetUrl;
}

function copyRequestHeaders(request: Request) {
  const headers = new Headers();
  request.headers.forEach((value, key) => {
    if (
      !HOP_BY_HOP_HEADERS.has(key.toLowerCase()) &&
      !['authorization', 'cookie', 'origin', 'referer'].includes(
        key.toLowerCase()
      )
    ) {
      headers.set(key, value);
    }
  });
  return headers;
}

function copyResponseHeaders(response: Response) {
  const headers = new Headers();
  response.headers.forEach((value, key) => {
    if (!HOP_BY_HOP_HEADERS.has(key.toLowerCase())) {
      headers.set(key, value);
    }
  });
  return headers;
}

const NULL_BODY_STATUSES = new Set([101, 103, 204, 205, 304]);

async function proxy(request: Request, context: RouteContext) {
  const { path } = await context.params;
  const method = request.method.toUpperCase();
  const realtime = path[0] === 'realtime';
  if (
    realtime &&
    (!['turma', 'certificado'].includes(path[1] ?? '') ||
      path.length > 3 ||
      (path[2] && path[2] !== 'negotiate') ||
      !['GET', 'POST', 'DELETE'].includes(method))
  )
    return new Response(null, { status: 404 });
  const hasBody = method !== 'GET' && method !== 'HEAD';
  const requestInit: RequestInit = {
    method,
    headers: copyRequestHeaders(request),
    cache: 'no-store',
    signal: request.signal
  };

  const session = await getToken({
    req: request as NextRequest,
    secret: process.env.NEXTAUTH_SECRET!
  });
  if (realtime && !session?.accessToken)
    return new Response(null, { status: 401 });
  if (session?.accessToken) {
    (requestInit.headers as Headers).set(
      'Authorization',
      `Bearer ${session.accessToken}`
    );
  }

  if (hasBody) {
    requestInit.body = await request.arrayBuffer();
  }

  const response = await fetch(buildTargetUrl(path, request), requestInit);

  // Respostas com status "null-body" (204/205/304) não podem ter body:
  // o construtor de Response lança TypeError se receber um ArrayBuffer aqui,
  // mesmo vazio.
  const body = NULL_BODY_STATUSES.has(response.status)
    ? null
    : await response.arrayBuffer();

  return new Response(body, {
    status: response.status,
    statusText: response.statusText,
    headers: copyResponseHeaders(response)
  });
}

export const dynamic = 'force-dynamic';

export {
  proxy as DELETE,
  proxy as GET,
  proxy as PATCH,
  proxy as POST,
  proxy as PUT
};
