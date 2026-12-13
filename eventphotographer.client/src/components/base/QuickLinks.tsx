import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import {
    SmilePlus,
    User,
    Hourglass,
    CalendarPlus,
    CalendarDays,
} from 'lucide-react';
import { useAuth } from '@/state/auth';
import { Permissions } from '@/api/auth';

export default function QuickLinks() {
    const { t } = useTranslation();
    const canCreateEvent = useAuth((state) =>
        state.can(Permissions.Events.Create),
    );

    return (
        <aside className="sidebar" aria-labelledby="sidebar-title">
            <h2 id="sidebar-title">{t('Quick links')}</h2>
            <nav aria-label={t('Quick links')} className="nav flex-column">
                {canCreateEvent ? (
                    <Link to="/events/new" className="nav-link">
                        <CalendarPlus className="me-2" />
                        {t('New event')}
                    </Link>
                ) : (
                    <div className="nav-link disabled">
                        <CalendarPlus className="me-2" />
                        {t('New event')}
                    </div>
                )}
                <Link to="/events" className="nav-link">
                    <CalendarDays className="me-2" />
                    {t('My events')}
                </Link>
                <Link to="/coming-soon" className="nav-link">
                    <Hourglass className="me-2" />
                    {t('Past events')}
                </Link>
                <Link to="/coming-soon" className="nav-link">
                    <User className="me-2" />
                    {t('Account')}
                </Link>
                <Link to="/join" className="nav-link">
                    <SmilePlus className="me-2" />
                    {t('Join')}
                </Link>
            </nav>
        </aside>
    );
}
