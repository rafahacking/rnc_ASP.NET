import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import Layout from './components/Layout';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import RncList from './pages/RncList';
import CreateRnc from './pages/CreateRnc';
import RncDetails from './pages/RncDetails';
import Profile from './pages/Profile';
import ManageUsers from './pages/ManageUsers';

const PrivateRoute = ({ children }) => {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary"></div>
      </div>
    );
  }

  return user ? children : <Navigate to="/login" />;
};

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route
            path="/"
            element={
              <PrivateRoute>
                <Layout>
                  <Dashboard />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="/rncs"
            element={
              <PrivateRoute>
                <Layout>
                  <RncList />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="/rncs/:id"
            element={
              <PrivateRoute>
                <Layout>
                  <RncDetails />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="/rncs/create"
            element={
              <PrivateRoute>
                <Layout>
                  <CreateRnc />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="/profile"
            element={
              <PrivateRoute>
                <Layout>
                  <Profile />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="/admin/users"
            element={
              <PrivateRoute>
                <Layout>
                  <ManageUsers />
                </Layout>
              </PrivateRoute>
            }
          />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;
