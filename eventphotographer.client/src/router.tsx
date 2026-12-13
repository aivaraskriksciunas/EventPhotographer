import {
    createBrowserRouter,
    Navigate,
    redirectDocument,
} from 'react-router-dom';
import { eventsRoutes } from './features/events/events.routes';
import AuthLayout from './layouts/AuthLayout';
import { authRoutes } from './features/auth/auth.routes';
import { publicEventsRoutes } from './features/public-events/public-events.routes';
import PageLayout from './layouts/PageLayout';
import HomePage from './features/HomePage';
import { authMiddleware } from './utils/middleware';

export const router = createBrowserRouter([
    {
        element: <PageLayout />,
        errorElement: <Navigate to="/404" />,
        children: [
            {
                path: '',
                element: <HomePage />,
            },
            ...publicEventsRoutes,
            {
                children: [...eventsRoutes],
                middleware: [authMiddleware],
            },
            {
                path: 'coming-soon',
                lazy: {
                    Component: async () =>
                        (await import('./pages/ComingSoonPage')).default,
                },
            },
        ],
    },
    {
        path: '/privacy-policy',
        loader: () => redirectDocument('/privacy-policy.html'),
    },
    {
        element: <AuthLayout />,
        errorElement: <Navigate to="/404" replace />,
        children: [{ path: '/' }, ...authRoutes],
    },
    {
        path: '/404',
        lazy: {
            Component: async () =>
                (await import('./pages/NotFoundErrorPage')).default,
        },
    },
]);
