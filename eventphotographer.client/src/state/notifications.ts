import { DateTime } from 'luxon';
import { create } from 'zustand';

type NotificationType = 'success' | 'danger' | 'info' | 'warning';

export const NotificationDuration = {
    Normal: 100000,
    Long: 20000,
};

export interface Notification {
    _id: number;
    title: string | null;
    message: string | null;
    type: NotificationType;
    created: DateTime;
    duration: number;
}

interface NotificationState {
    notifications: Notification[];
    addNotification: (notification: {
        title?: string | null;
        message: string | null;
        type?: NotificationType | null;
        duration?: number;
    }) => number;
    removeNotification: (id: number) => void;
}

let counter = 0;

export const useNotifications = create<NotificationState>((set, get) => ({
    notifications: [],

    addNotification: (notification) => {
        const id = counter++;
        const duration = notification.duration ?? NotificationDuration.Normal;

        set((state) => ({
            notifications: [
                ...state.notifications,
                {
                    _id: id,
                    title: notification.title ?? null,
                    message: notification.message ?? null,
                    type: notification.type ?? 'danger',
                    duration: duration,
                    created: DateTime.now(),
                },
            ],
        }));

        setTimeout(() => get().removeNotification(id), duration);

        return id;
    },

    removeNotification: (id: number) => {
        set((state) => ({
            notifications: state.notifications.filter((n) => n._id !== id),
        }));
    },
}));
