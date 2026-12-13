import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { RouterProvider } from 'react-router-dom';
import { router } from './router.jsx';

import './scss/index.scss';
import 'bootstrap';
import './i18n.js';
import ServicesWrapper from './components/ServicesWrapper.js';
import FileUploaderWrapper from './components/FileUploaderWrapper.js';
import ToastNotificationWrapper from './components/ToastNotificationWrapper.js';

createRoot(document.getElementById('root')!).render(
    <StrictMode>
        <ServicesWrapper>
            <ToastNotificationWrapper>
                <FileUploaderWrapper>
                    <RouterProvider router={router} />
                </FileUploaderWrapper>
            </ToastNotificationWrapper>
        </ServicesWrapper>
    </StrictMode>,
);
