import React from 'react';
import { BrowserRouter as Router, Route, Routes, Navigate, Outlet } from 'react-router-dom';
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material';

import AdminLayout from './components/Layout/AdminLayout';
import LoginPage from './pages/LoginPage';

// This would in reality check for a valid auth token
const useAuth = () => {
    // For now, let's pretend the user is always authenticated
    const user = { loggedIn: true };
    return user && user.loggedIn;
};

// A wrapper for protected routes
const ProtectedRoute = () => {
    const isAuth = useAuth();
    return isAuth ? <AdminLayout /> : <Navigate to="/login" />;
};

// Placeholder page components
const DashboardPage = () => <h2>Dashboard</h2>;
const UserManagementPage = () => <h2>User Management</h2>;
const RoleManagementPage = () => <h2>Role Management</h2>;

function App() {
  const theme = createTheme();

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Router>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route element={<ProtectedRoute />}>
            <Route path="/" element={<DashboardPage />} />
            <Route path="/users" element={<UserManagementPage />} />
            <Route path="/roles" element={<RoleManagementPage />} />
          </Route>
        </Routes>
      </Router>
    </ThemeProvider>
  );
}

export default App;
