import React from 'react'
import ReactDOM from 'react-dom/client'
import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import App from './app/App'
import Dashboard from './features/dashboard/Dashboard'
import './index.css'

import Placeholder from './shared/Placeholder'

const router = createBrowserRouter([
  {
    path: '/',
    element: <App />,
    children: [
      {
        index: true,
        element: <Dashboard />,
      },
      {
        path: 'employees',
        element: <Placeholder title="Employees" />,
      },
      {
        path: 'contributions',
        element: <Placeholder title="Contributions" />,
      },
      {
        path: 'reports',
        element: <Placeholder title="Reports" />,
      },
      {
        path: 'compliance',
        element: <Placeholder title="Compliance" />,
      },
      {
        path: 'settings',
        element: <Placeholder title="Settings" />,
      },
    ],
  },
])

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <RouterProvider router={router} />
  </React.StrictMode>,
)
