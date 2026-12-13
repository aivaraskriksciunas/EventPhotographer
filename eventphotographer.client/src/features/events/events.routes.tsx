import { RouteObject } from 'react-router-dom';
import ListEventsPage from './pages/ListEventsPage';
import { eventsApi } from '@/api/events';
import ViewEventPage from './pages/ViewEventPage';
import DashboardLayout from '@/layouts/DashboardLayout';
import { Permissions } from '@/api/auth';
import { requirePermissionFactory } from '@/utils/middleware';

export const eventsRoutes: RouteObject[] = [
    {
        element: <DashboardLayout />,
        path: '/events',
        children: [
            {
                path: '',
                element: <ListEventsPage />,
                loader: async () => eventsApi.getAllEvents(1),
            },
            {
                path: 'new',
                middleware: [
                    requirePermissionFactory(Permissions.Events.Create),
                ],
                lazy: {
                    Component: async () =>
                        (await import('./pages/NewEventPage')).default,
                },
            },
            {
                id: 'view-event',
                path: ':eventId',
                loader: async ({ params }) => {
                    const [event, media] = await Promise.all([
                        eventsApi.getEvent(params.eventId!),
                        eventsApi.getEventMedia(params.eventId!, {
                            page: 1,
                            pageSize: 16,
                        }),
                    ]);

                    return { event, media };
                },
                children: [
                    {
                        path: '',
                        element: <ViewEventPage />,
                    },
                    {
                        path: 'share',
                        lazy: {
                            Component: async () =>
                                (await import('./pages/ShareEventPage'))
                                    .default,
                        },
                        loader: async ({ params }) => {
                            return await eventsApi.getShareableLinks(
                                params.eventId!,
                            );
                        },
                    },
                ],
            },
        ],
    },
];
