import { EventDetailedResponse, EventResponse, eventsApi } from '@/api/events';
import { formatLongDateTime } from '@/utils/date';
import { Calendar, Database, Image, UserIcon } from 'lucide-react';
import { Link, useLoaderData } from 'react-router-dom';
import { DateTime } from 'luxon';
import { useTranslation } from 'react-i18next';
import { PagedResponse } from '@/api/client';
import { useAuth } from '@/state/auth';
import { Permissions } from '@/api/auth';
import { useEffect, useState } from 'react';
import Button from '@/components/ui/Button';
import { useNotifications } from '@/state/notifications';

export default function ListEventsPage() {
    const { t } = useTranslation();
    const notifications = useNotifications();
    const loaderData = useLoaderData<PagedResponse<EventDetailedResponse>>();
    const [page, setPage] = useState(loaderData.page);
    const [hasNextPage, setHasNextPage] = useState(loaderData.hasNextPage);
    const [events, setEvents] = useState(loaderData.items);
    const [isLoading, setIsLoading] = useState(false);
    const canCreateEvent = useAuth((state) =>
        state.can(Permissions.Events.Create),
    );

    if (!events && canCreateEvent) {
        return (
            <div>
                {t('No current events')}.
                <Link to="/events/new">{t('Create event')}</Link>
            </div>
        );
    } else if (!events && !canCreateEvent) {
        return (
            <div>{t('Confirm your email to register your first event')}</div>
        );
    }

    const gigabyteFormatter = new Intl.NumberFormat(undefined, {
        maximumFractionDigits: 2,
        unit: 'gigabyte',
        unitDisplay: 'short',
        style: 'unit',
    });

    useEffect(() => {
        if (page === 1) {
            return;
        }

        setIsLoading(true);
        const load = async () => {
            try {
                const result = await eventsApi.getAllEvents(page);
                setEvents([...events, ...result.items]);
                setHasNextPage(result.hasNextPage);
            } catch {
                notifications.addNotification({
                    title: t('An error occurred'),
                    message: t(
                        'Could not load event list. Please refresh the page and try again later.',
                    ),
                    type: 'danger',
                });
            } finally {
                setIsLoading(false);
            }
        };
        load();
    }, [page]);

    return (
        <div className="">
            {events.map((event: EventDetailedResponse) => (
                <div className="card mb-3" key={event.id}>
                    <div className="card-body">
                        <div className="d-flex align-items-center">
                            <Link to={`/events/${event.id}`}>
                                <h4 className="card-title me-2">
                                    {event.name}
                                </h4>
                            </Link>
                            <EventStatusBadge event={event} />
                        </div>
                        <div className="card-meta">
                            <div className="d-flex align-items-center">
                                <Calendar className="me-1" />
                                {formatLongDateTime(event.startDate)} -{' '}
                                {formatLongDateTime(event.endDate)}
                            </div>
                            <div className="icon-row">
                                {event.participantCount ? (
                                    <span className="d-flex align-items-center">
                                        <UserIcon className="me-1" />{' '}
                                        {event.participantCount}
                                    </span>
                                ) : null}
                                {event.mediaCount ? (
                                    <span className="d-flex align-items-center">
                                        <Image className="me-1" />
                                        {event.mediaCount}
                                    </span>
                                ) : null}
                                {event.spaceUsed ? (
                                    <span className="d-flex align-items-center">
                                        <Database className="me-1" />
                                        {gigabyteFormatter.format(
                                            event.spaceUsed /
                                                1024 /
                                                1024 /
                                                1024,
                                        )}
                                    </span>
                                ) : null}
                            </div>
                        </div>
                    </div>
                </div>
            ))}
            {hasNextPage && (
                <div className="d-flex justify-content-center">
                    <Button
                        onClick={() => setPage(page + 1)}
                        loading={isLoading}
                    >
                        {t('Load more')}
                    </Button>
                </div>
            )}
        </div>
    );
}

function EventStatusBadge({ event }: { event: EventResponse }) {
    const { t } = useTranslation();
    const now = DateTime.now();
    const start = DateTime.fromISO(event.startDate);
    const end = DateTime.fromISO(event.endDate);

    if (now < start) {
        return <span className="badge bg-secondary">{start.toRelative()}</span>;
    } else if (now <= end) {
        return <span className="badge bg-success">{t('Active')}</span>;
    }

    return <span className="badge bg-secondary">{t('Past')}</span>;
}
