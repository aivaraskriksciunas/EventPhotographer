import { Notification, useNotifications } from '@/state/notifications';
import clsx from 'clsx';
import { X } from 'lucide-react';
import { AnimatePresence, motion } from 'motion/react';

export default function ({ children }: { children: React.ReactNode }) {
    const notifications = useNotifications((state) => state.notifications);

    return (
        <>
            {children}

            <div className="toast-container position-fixed bottom-0 end-0 p-3">
                <AnimatePresence>
                    {notifications.map((n) => (
                        <Toast notification={n} key={n._id} />
                    ))}
                </AnimatePresence>
            </div>
        </>
    );
}

const Toast = ({ notification }: { notification: Notification }) => {
    const removeNotification = useNotifications(
        (state) => state.removeNotification,
    );

    return (
        <motion.div
            className={clsx('toast show', {
                'toast-success': notification.type === 'success',
                'toast-warning': notification.type === 'warning',
                'toast-danger': notification.type === 'danger',
                'toast-info': notification.type === 'info',
            })}
            role="alert"
            aria-live="assertive"
            aria-atomic="true"
            initial={{
                opacity: 0,
                transform: 'translateX(25%)',
            }}
            animate={{
                opacity: 1,
                transform: 'translateY(0)',
                transition: { duration: 0.3 },
            }}
            exit={{ opacity: 0, transform: 'translateX(25%)' }}
        >
            <div className="toast-header d-flex justify-content-between">
                <span>{notification.title}</span>
                <X onClick={() => removeNotification(notification._id)} />
            </div>
            <div className="toast-body">{notification.message}</div>
        </motion.div>
    );
};
