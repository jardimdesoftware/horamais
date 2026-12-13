'use client';

import { FaBuilding, FaClock, FaCalendarAlt, FaDownload } from 'react-icons/fa';

import { formatCalendarDate } from '@/lib/calendarDate';

interface Certificate {
  id: string;
  title: string;
  local: string;
  description: string;
  hours: number;
  date: string;
  dateEnd: string;
  category: string;
  status: string;
  justificativaRejeicao?: string | null | undefined;
  cargaHorariaOriginal?: number | null;
  cargaHorariaCorrigida?: boolean;
}

interface ViewCertificateProps {
  certificate: Certificate;
  onClick?: (id: string) => void; // novo
}

export default function ViewCertificate({
  certificate,
  onClick
}: ViewCertificateProps) {
  const getStatusColor = (status: string) => {
    switch (status) {
      case 'APROVADO':
        return 'bg-green-100 text-green-800';
      case 'REPROVADO':
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-yellow-100 text-yellow-800';
    }
  };

  const getStatusLabel = (status: string) => {
    switch (status) {
      case 'APROVADO':
        return 'Aprovado';
      case 'REPROVADO':
        return 'Reprovado';
      default:
        return 'Pendente';
    }
  };

  return (
    <div className="bg-white rounded-lg p-4 shadow-sm border border-gray-100 hover:shadow-md transition-shadow">
      <div className="flex flex-col gap-4">
        <div className="flex justify-between items-start">
          <h3 className="text-lg font-semibold text-gray-900">
            {certificate.title}
          </h3>
          <span
            className={`px-3 py-1 rounded-full text-xs font-medium ${getStatusColor(
              certificate.status
            )}`}
          >
            {getStatusLabel(certificate.status)}
          </span>
        </div>

        <p className="text-sm text-gray-600">{certificate.description}</p>

        <div className="flex flex-col gap-2 text-sm">
          <div className="flex items-center gap-2 text-gray-600">
            <FaBuilding className="text-blue-600" />
            <span>{certificate.local}</span>
          </div>
          <div className="flex items-center gap-2 text-gray-600">
            <FaClock className="text-blue-600" />
            <span>{certificate.hours} horas</span>
          </div>
          <div className="flex items-center gap-2 text-gray-600">
            <FaCalendarAlt className="text-blue-600" />
            <span>
              {formatCalendarDate(certificate.date)} -{' '}
              {formatCalendarDate(certificate.dateEnd)}
            </span>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <span className="text-xs font-medium text-blue-600 bg-blue-50 px-2.5 py-1 rounded-full">
            {certificate.category}
          </span>
        </div>

        {certificate.status === 'APROVADO' &&
          certificate.cargaHorariaCorrigida && (
            <div className="bg-yellow-50 border border-yellow-300 rounded-lg p-3">
              <p className="text-xs font-semibold text-yellow-800 mb-1">
                Carga horária corrigida pela coordenação
              </p>
              <p className="text-sm text-yellow-900">
                Horas validadas: <strong>{certificate.hours}h</strong>
                {certificate.cargaHorariaOriginal !== null &&
                  certificate.cargaHorariaOriginal !== undefined && (
                    <span className="text-xs text-yellow-700 ml-1">
                      (você informou {certificate.cargaHorariaOriginal}h)
                    </span>
                  )}
              </p>
            </div>
          )}

        {certificate.status === 'REPROVADO' && (
          <div className="bg-red-50 border border-red-200 rounded-lg p-3">
            <p className="text-xs font-semibold text-red-700 mb-1">
              Motivo da Reprovação
            </p>
            <p className="text-sm text-red-800 break-words max-h-32 overflow-y-auto">
              {certificate.justificativaRejeicao || 'Motivo não registrado.'}
            </p>
          </div>
        )}

        <button
          className="flex items-center gap-2 text-sm font-medium text-blue-600 hover:text-blue-800 transition-colors cursor-pointer"
          onClick={() => onClick?.(certificate.id)}
        >
          <FaDownload />
          Ver certificado
        </button>
      </div>
    </div>
  );
}
