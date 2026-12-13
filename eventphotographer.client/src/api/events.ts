import {
    fetchApi,
    PagedResponse,
    PaginationQueryParameters,
} from '@/api/client';

interface CreateEventRequest {
    name: string;
    startDate: string;
    duration: string;
}

export interface JoinEventRequest {
    code: string;
    name: string;
}

export interface EventResponse {
    id: string;
    name: string;
    startDate: string;
    endDate: string;
}

export interface EventDetailedResponse {
    id: string;
    name: string;
    startDate: string;
    endDate: string;
    participantCount?: number;
    spaceUsed?: number;
    mediaCount?: number;
}

export interface EventShareableLinkResponse {
    id: string;
    code: string;
    event?: EventResponse;
    whatsAppMessageLink: WhatsAppMessageLinkResponse | null;
}

export interface WhatsAppMessageLinkResponse {
    id: string;
    status: string;
    url: string;
}

export interface ParticipantResponse {
    token: string;
    event: EventResponse;
    name: string;
    createdAt: string;
    eventShareableLink: EventShareableLinkResponse | null;
}

export interface EventMediaFileResponse {
    id: string;
    mimeType: string;
    fileSize: number;
    fileType: 'Original' | 'Thumbnail';
}

export interface EventMediaResponse {
    id: string;
    createdAt: string;
    participant: {
        name: string;
        id: string;
    } | null;
    files: EventMediaFileResponse[];
}

export type MediaSortOrder = 'NewestFirst' | 'OldestFirst';

export const eventsApi = {
    createEvent: async (request: CreateEventRequest) =>
        fetchApi<EventResponse>('/api/events', 'POST', request),
    getAllEvents: async (page: number = 1) =>
        fetchApi<PagedResponse<EventDetailedResponse>>(
            '/api/events',
            'GET',
            null,
            {
                params: { page },
            },
        ),
    getEvent: async (eventId: string) =>
        fetchApi<EventDetailedResponse>(`/api/events/${eventId}`),
    getEventDurationOptions: async () =>
        fetchApi<string[]>('/api/events/durations'),

    getShareableLinks: async (eventId: string) =>
        fetchApi<EventShareableLinkResponse[]>(
            `/api/events/${eventId}/shareableLinks/`,
        ),
    getShareableLinkByCode: async (code: string) =>
        fetchApi<EventShareableLinkResponse>(`/api/participants/check/${code}`),
    createShareableLink: async (eventId: string) =>
        fetchApi<EventShareableLinkResponse>(
            `/api/events/${eventId}/shareableLinks/`,
            'POST',
        ),

    joinEvent: async (request: JoinEventRequest) =>
        fetchApi<ParticipantResponse>(
            `/api/participants/join`,
            'POST',
            request,
        ),
    getCurrentEvent: async () =>
        fetchApi<ParticipantResponse>(`/api/participants/current`),
    leaveCurrentEvent: async () => fetchApi<null>(`/api/participants/leave`),

    getEventMedia: async (
        eventId: string,
        pagination: PaginationQueryParameters,
    ) => {
        return fetchApi<PagedResponse<EventMediaResponse>>(
            `/api/events/${eventId}/media`,
            'GET',
            null,
            { params: pagination },
        );
    },
    getEventArchive: async (eventId: string) =>
        fetchApi<EventMediaResponse | null>(
            `/api/events/${eventId}/media/archives`,
        ),
};
