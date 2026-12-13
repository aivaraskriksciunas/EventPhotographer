import { useAuth } from '@/state/auth';
import { useNotifications } from '@/state/notifications';
import { MiddlewareFunction, redirect } from 'react-router-dom';
import { authApi } from '@/api/auth';
import i18n from '@/i18n';

export const requirePermissionFactory = (permission: string) => {
    return async () => {
        const user = useAuth.getState().user;

        if (!user || !useAuth.getState().can(permission)) {
            return new Response('Forbidden', { status: 403 });
        }

        return null;
    };
};

export const authMiddleware: MiddlewareFunction = async (_, next) => {
    let currentUser = useAuth.getState().user;
    const setCurrentUser = useAuth.getState().setUser;

    if (null == currentUser) {
        try {
            currentUser = await authApi.getCurrentUser();
        } catch {
            useNotifications.getState().addNotification({
                type: 'danger',
                title: i18n.t('You are not logged in.'),
                message: i18n.t('Please log in to continue.'),
                duration: 100000,
            });
        }
    }

    if (null == currentUser) {
        throw redirect('/login');
    }

    setCurrentUser(currentUser);
    await next();
};
