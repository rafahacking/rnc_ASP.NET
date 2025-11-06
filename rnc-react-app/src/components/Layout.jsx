import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { LogOut, User, Users, LayoutDashboard, FileText, Plus } from 'lucide-react';

const Layout = ({ children }) => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate('/login');
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <nav className="bg-primary shadow-lg">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between h-16">
            <div className="flex items-center space-x-8">
              <Link to="/" className="flex items-center space-x-2 text-white font-bold text-xl">
                <FileText className="h-6 w-6" />
                <span>RNC System</span>
              </Link>
              
              {user && (
                <div className="hidden md:flex space-x-4">
                  <Link
                    to="/"
                    className="flex items-center space-x-1 text-white/90 hover:text-white px-3 py-2 rounded-md text-sm font-medium transition-colors"
                  >
                    <LayoutDashboard className="h-4 w-4" />
                    <span>Dashboard</span>
                  </Link>
                  <Link
                    to="/rncs"
                    className="flex items-center space-x-1 text-white/90 hover:text-white px-3 py-2 rounded-md text-sm font-medium transition-colors"
                  >
                    <FileText className="h-4 w-4" />
                    <span>RNCs</span>
                  </Link>
                  <Link
                    to="/rncs/create"
                    className="flex items-center space-x-1 text-white/90 hover:text-white px-3 py-2 rounded-md text-sm font-medium transition-colors"
                  >
                    <Plus className="h-4 w-4" />
                    <span>Nova RNC</span>
                  </Link>
                </div>
              )}
            </div>

            {user && (
              <div className="flex items-center space-x-4">
                <div className="relative group">
                  <button className="flex items-center space-x-2 text-white hover:text-white/90 transition-colors">
                    <User className="h-5 w-5" />
                    <span className="text-sm font-medium">{user.fullName}</span>
                  </button>
                  
                  <div className="absolute right-0 mt-2 w-48 bg-white rounded-md shadow-lg py-1 hidden group-hover:block z-50">
                    <Link
                      to="/profile"
                      className="flex items-center space-x-2 px-4 py-2 text-sm text-gray-700 hover:bg-gray-100"
                    >
                      <User className="h-4 w-4" />
                      <span>Meu Perfil</span>
                    </Link>
                    
                    {user.isAdmin && (
                      <Link
                        to="/admin/users"
                        className="flex items-center space-x-2 px-4 py-2 text-sm text-gray-700 hover:bg-gray-100"
                      >
                        <Users className="h-4 w-4" />
                        <span>Painel de Usuários</span>
                      </Link>
                    )}
                    
                    <button
                      onClick={handleLogout}
                      className="flex items-center space-x-2 w-full px-4 py-2 text-sm text-gray-700 hover:bg-gray-100"
                    >
                      <LogOut className="h-4 w-4" />
                      <span>Sair</span>
                    </button>
                  </div>
                </div>
              </div>
            )}
          </div>
        </div>
      </nav>

      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {children}
      </main>

      <footer className="bg-white border-t border-gray-200 mt-auto">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4">
          <p className="text-center text-sm text-gray-500">
            © 2024 RNC System. Todos os direitos reservados.
          </p>
        </div>
      </footer>
    </div>
  );
};

export default Layout;
