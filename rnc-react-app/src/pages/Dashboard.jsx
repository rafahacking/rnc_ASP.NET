import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { rncService } from '../services/api';
import { Chart as ChartJS, ArcElement, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from 'chart.js';
import { Pie, Bar } from 'react-chartjs-2';
import { FileText, AlertCircle, CheckCircle, Clock, XCircle } from 'lucide-react';

ChartJS.register(ArcElement, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const Dashboard = () => {
  const [dashboard, setDashboard] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    try {
      const data = await rncService.getDashboard();
      setDashboard(data);
    } catch (error) {
      console.error('Erro ao carregar dashboard:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary"></div>
      </div>
    );
  }

  const statusData = {
    labels: ['Em Aberto', 'Em Andamento', 'Resolvida', 'Cancelada'],
    datasets: [{
      data: [
        dashboard?.statusSummary?.aberta || 0,
        dashboard?.statusSummary?.emAndamento || 0,
        dashboard?.statusSummary?.resolvida || 0,
        dashboard?.statusSummary?.cancelada || 0,
      ],
      backgroundColor: ['#0a3d62', '#0a3d62', '#0a3d62', '#0a3d62'],
      borderWidth: 0,
    }],
  };

  const priorityData = {
    labels: ['Baixa', 'Média', 'Alta', 'Crítica'],
    datasets: [{
      data: [
        dashboard?.prioritySummary?.baixa || 0,
        dashboard?.prioritySummary?.media || 0,
        dashboard?.prioritySummary?.alta || 0,
        dashboard?.prioritySummary?.critica || 0,
      ],
      backgroundColor: ['#10b981', '#f59e0b', '#ef4444', '#dc2626'],
      borderWidth: 0,
    }],
  };

  const chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom',
        labels: {
          font: { weight: 'bold', size: 12 },
          padding: 15,
        },
      },
      tooltip: {
        callbacks: {
          label: (context) => {
            const total = context.dataset.data.reduce((a, b) => a + b, 0);
            const percentage = ((context.parsed / total) * 100).toFixed(1);
            return `${context.label}: ${context.parsed} (${percentage}%)`;
          },
        },
      },
    },
  };

  const barOptions = {
    ...chartOptions,
    scales: {
      y: {
        beginAtZero: true,
        ticks: {
          font: { weight: 'bold' },
        },
      },
      x: {
        ticks: {
          font: { weight: 'bold' },
        },
      },
    },
  };

  const stats = [
    {
      name: 'Total de RNCs',
      value: dashboard?.totalRncs || 0,
      icon: FileText,
      color: 'bg-blue-500',
    },
    {
      name: 'Em Aberto',
      value: dashboard?.statusSummary?.aberta || 0,
      icon: AlertCircle,
      color: 'bg-yellow-500',
    },
    {
      name: 'Resolvidas',
      value: dashboard?.statusSummary?.resolvida || 0,
      icon: CheckCircle,
      color: 'bg-green-500',
    },
    {
      name: 'Em Andamento',
      value: dashboard?.statusSummary?.emAndamento || 0,
      icon: Clock,
      color: 'bg-orange-500',
    },
  ];

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h1 className="text-3xl font-bold text-gray-900">Dashboard</h1>
        <Link
          to="/rncs/create"
          className="btn-primary"
        >
          Nova RNC
        </Link>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        {stats.map((stat) => (
          <div key={stat.name} className="card">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-gray-600">{stat.name}</p>
                <p className="text-3xl font-bold text-gray-900 mt-2">{stat.value}</p>
              </div>
              <div className={`${stat.color} p-3 rounded-lg`}>
                <stat.icon className="h-6 w-6 text-white" />
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="card">
          <h2 className="text-xl font-bold text-gray-900 mb-4">RNCs por Status</h2>
          <div style={{ height: '350px' }}>
            <Bar data={statusData} options={barOptions} />
          </div>
        </div>

        <div className="card">
          <h2 className="text-xl font-bold text-gray-900 mb-4">RNCs por Prioridade</h2>
          <div style={{ height: '350px' }}>
            <Pie data={priorityData} options={chartOptions} />
          </div>
        </div>
      </div>

      <div className="card">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-xl font-bold text-gray-900">RNCs Recentes</h2>
          <Link to="/rncs" className="text-primary hover:text-primary/80 font-medium">
            Ver todas →
          </Link>
        </div>
        
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-primary">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-bold text-white uppercase tracking-wider">
                  Número
                </th>
                <th className="px-6 py-3 text-left text-xs font-bold text-white uppercase tracking-wider">
                  Título
                </th>
                <th className="px-6 py-3 text-left text-xs font-bold text-white uppercase tracking-wider">
                  Status
                </th>
                <th className="px-6 py-3 text-left text-xs font-bold text-white uppercase tracking-wider">
                  Prioridade
                </th>
                <th className="px-6 py-3 text-left text-xs font-bold text-white uppercase tracking-wider">
                  Data
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {dashboard?.recentRncs?.map((rnc) => (
                <tr key={rnc.id} className="hover:bg-gray-50">
                  <td className="px-6 py-4 whitespace-nowrap">
                    <Link to={`/rncs/${rnc.id}`} className="text-primary hover:text-primary/80 font-medium">
                      {rnc.number}
                    </Link>
                  </td>
                  <td className="px-6 py-4">
                    <div className="text-sm font-medium text-gray-900">{rnc.title}</div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <span className="px-3 py-1 inline-flex text-xs leading-5 font-semibold rounded-full bg-primary text-white">
                      {rnc.statusDisplay}
                    </span>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <span className={`px-3 py-1 inline-flex text-xs leading-5 font-semibold rounded-full ${
                      rnc.priority === 4 ? 'bg-red-100 text-red-800' :
                      rnc.priority === 3 ? 'bg-orange-100 text-orange-800' :
                      rnc.priority === 2 ? 'bg-yellow-100 text-yellow-800' :
                      'bg-green-100 text-green-800'
                    }`}>
                      {rnc.priorityDisplay}
                    </span>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {new Date(rnc.createdAt).toLocaleDateString('pt-BR')}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
