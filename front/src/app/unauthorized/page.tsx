import Link from 'next/link';

import Header from '@/components/Header';
import { Button } from '@/components/ui/button';

export default function UnauthorizedPage() {
  return (
    <>
      <Header />
      <main className="mx-auto max-w-xl px-6 py-16 text-center">
        <h1 className="text-2xl font-semibold text-gray-800">
          Acesso não permitido
        </h1>
        <p className="mt-4 text-gray-600">
          Seu perfil não tem permissão para acessar esta página. Volte ao início
          para continuar nos recursos disponíveis para sua conta.
        </p>
        <Button asChild className="mt-6">
          <Link href="/">Voltar ao início</Link>
        </Button>
      </main>
    </>
  );
}
