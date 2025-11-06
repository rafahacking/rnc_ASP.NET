import { useEffect, useState, useMemo } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { rncService } from '../services/api';
import {
  ArrowLeft,
  CalendarDays,
  ClipboardList,
  FileText,
  Loader2,
  MessageCircle,
  ShieldCheck,
  User,
  Users,
  AlertTriangle
} from 'lucide-react';

const statusOptions = [
  { label: 'Aberta', value: 1 },
  { label: 'Em Andamento', value: 2 },
  { label: 'Resolvida', value: 3 },
  { label: 'Cancelada', value: 4 }
];

const priorityPills = {
  1: 'bg-green-100 text-green-800',
  2: 'bg-yellow-100 text-yellow-800',
  3: 'bg-orange-100 text-orange-800',
  4: 'bg-red-100 text-red-800'
};

const RncDetails = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();

  const [rnc, setRnc] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [status, setStatus] = useState('');
  const [savingStatus, setSavingStatus] = useState(false);

  useEffect(() => {
    loadRnc();
  }, [id]);

  const loadRnc = async () => {
    setLoading(true);
    setError('');

    try {
      const data = await rncService.getById(id);
      setRnc(data);
      setStatus(data.status);
    } catch (err) {
      console.error('Erro ao carregar RNC:', err);
      setError('Não foi possível carregar os detalhes da RNC.');
    } finally {
      setLoading(false);
    }
  };

  const handleStatusChange = async (e) => {
    const newStatus = Number(e.target.value);
    setStatus(newStatus);
  };

  const submitStatusUpdate = async (e) => {
    e.preventDefault();
    setSavingStatus(true);
    setError('');

    try {
      await rncService.updateStatus(Number(id), Number(status));
      await loadRnc();
    } catch (err) {
      console.error('Erro ao atualizar status:', err);
      setError('Não foi possível atualizar o status.');
    } finally {
      setSavingStatus(false);
    }
  };

  const statusInfo = useMemo(() => {
    if (!rnc) return null;
    const option = statusOptions.find((opt) => opt.value === rnc.status);
    return option ? option.label : 'Desconhecido';
  }, [rnc]);

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <Loader2 className="h-12 w-12 animate-spin text-primary" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="card">
        <div className="flex items-center space-x-3 text-red-600">
          <AlertTriangle className="h-5 w-5" />
          <span>{error}</span>
        </div>
        <button
          onClick={loadRnc}
          className="btn-secondary mt-4"
        >
          Tentar novamente
        </button>
      </div>
    );
  }

  if (!rnc) {
    return null;
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <button
          onClick={() => navigate(-1)}
          className="inline-flex items-center space-x-2 text-gray-600 hover:text-gray-900"
        >
          <ArrowLeft className="h-5 w-5" />
          <span>Voltar</span>
        </button>

        <div className="flex items-center space-x-3">
          <span className={`px-3 py-1 rounded-full text-sm font-semibold ${priorityPills[rnc.priority] ?? 'bg-gray-100 text-gray-800'}`}>
            {rnc.priorityDisplay}
          </span>
          <span className="px-3 py-1 rounded-full text-sm font-semibold bg-primary text-white">
            {statusInfo}
          </span>
        </div>
      </div>

      <div className="card">
        <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold text-gray-900 mb-2">{rnc.title}</h1>
            <p className="text-sm font-medium text-primary">{rnc.number}</p>
          </div>
          <div className="flex flex-wrap gap-4 text-sm text-gray-500">
            <div className="flex items-center space-x-2">
              <CalendarDays className="h-5 w-5" />
              <span>Criada em {new Date(rnc.createdAt).toLocaleDateString('pt-BR')}</span>
            </div>
            {rnc.dueDate && (
              <div className="flex items-center space-x-2">
                <ShieldCheck className="h-5 w-5" />
                <span>Prazo {new Date(rnc.dueDate).toLocaleDateString('pt-BR')}</span>
              </div>
            )}
          </div>
        </div>

        <div className="mt-6 grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="bg-gray-50 rounded-lg p-5">
            <h2 className="text-sm font-semibold text-gray-500 uppercase mb-3">Descrição</h2>
            <p className="text-gray-700 leading-relaxed whitespace-pre-line">{rnc.description}</p>
          </div>

          <div className="space-y-4">
            <div className="flex items-start space-x-4">
              <User className="h-5 w-5 text-primary mt-1" />
              <div>
                <p className="text-sm font-medium text-gray-500">Criado por</p>
                <p className="text-gray-900">{rnc.createdByUser.fullName}</p>
                <p className="text-sm text-gray-500">{rnc.createdByUser.department}</p>
              </div>
            </div>

            {rnc.assignedToUser && (
              <div className="flex items-start space-x-4">
                <Users className="h-5 w-5 text-primary mt-1" />
                <div>
                  <p className="text-sm font-medium text-gray-500">Responsável</p>
                  <p className="text-gray-900">{rnc.assignedToUser.fullName}</p>
                  <p className="text-sm text-gray-500">{rnc.assignedToUser.department}</p>
                </div>
              </div>
            )}

            {rnc.closedAt && (
              <div className="flex items-start space-x-4">
                <ClipboardList className="h-5 w-5 text-primary mt-1" />
                <div>
                  <p className="text-sm font-medium text-gray-500">Finalizada em</p>
                  <p className="text-gray-900">{new Date(rnc.closedAt).toLocaleDateString('pt-BR')}</p>
                </div>
              </div>
            )}
          </div>
        </div>
      </div>

      {user?.isAdmin && (
        <div className="card">
          <form className="space-y-4" onSubmit={submitStatusUpdate}>
            <h2 className="text-xl font-semibold text-gray-900 flex items-center space-x-2">
              <FileText className="h-5 w-5 text-primary" />
              <span>Atualizar Status</span>
            </h2>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label htmlFor="status" className="block text-sm font-medium text-gray-700 mb-2">
                  Status da RNC
                </label>
                <select
                  id="status"
                  value={status}
                  onChange={handleStatusChange}
                  className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary focus:border-transparent"
                >
                  {statusOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="flex justify-end">
              <button
                type="submit"
                disabled={savingStatus}
                className="btn-primary flex items-center space-x-2 disabled:opacity-50"
              >
                <FileText className="h-4 w-4" />
                <span>{savingStatus ? 'Salvando...' : 'Salvar status'}</span>
              </button>
            </div>
          </form>
        </div>
      )}

      {(rnc.comments?.length ?? 0) > 0 && (
        <div className="card">
          <h2 className="text-xl font-semibold text-gray-900 flex items-center space-x-2 mb-4">
            <MessageCircle className="h-5 w-5 text-primary" />
            <span>Comentários</span>
          </h2>
          <div className="space-y-4">
            {rnc.comments.map((comment) => (
              <div key={comment.id} className="border border-gray-100 rounded-lg p-4">
                <div className="flex justify-between items-center mb-2">
                  <span className="text-sm font-semibold text-gray-700">{comment.userName}</span>
                  <span className="text-xs text-gray-400">{new Date(comment.createdAt).toLocaleString('pt-BR')}</span>
                </div>
                <p className="text-gray-600">{comment.content}</p>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};

export default RncDetails;
