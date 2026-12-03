import {
  Navigate,
  Route,
  Routes,
} from 'react-router-dom'

import DashboardPage from './features/dashboard/pages/DashboardPage'
import SectionPlaceholderPage from './features/layout/pages/SectionPlaceholderPage'
import PeoplePage from './features/people/pages/PeoplePage'

function AppRoutes() {
  return (
    <Routes>
      <Route
        path="/"
        element={<Navigate to="/dashboard" replace />}
      />

      <Route
        path="/dashboard"
        element={<DashboardPage />}
      />

      <Route
        path="/products"
        element={
          <SectionPlaceholderPage
            title="الأصناف"
            description="إدارة أصناف المتجر."
          />
        }
      />

      <Route
        path="/customers"
        element={
          <PeoplePage
            key="customers"
            initialRoleFilter="Customers"
          />
        }
      />

      <Route
        path="/suppliers"
        element={
          <PeoplePage
            key="suppliers"
            initialRoleFilter="Suppliers"
          />
        }
      />

      <Route
        path="/sales"
        element={
          <SectionPlaceholderPage
            title="المبيعات"
            description="إدارة عمليات البيع."
          />
        }
      />

      <Route
        path="/purchases"
        element={
          <SectionPlaceholderPage
            title="المشتريات"
            description="إدارة عمليات الشراء."
          />
        }
      />

      <Route
        path="*"
        element={<Navigate to="/dashboard" replace />}
      />
    </Routes>
  )
}

export default AppRoutes
