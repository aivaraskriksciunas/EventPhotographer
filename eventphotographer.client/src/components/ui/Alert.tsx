export interface AlertProps {
    children: React.ReactNode | string;
    type: 'error' | 'success' | 'info';
}

export function Alert({ type, children }: AlertProps) {
    let alertClass = '';
    switch (type) {
        case 'error':
            alertClass = 'alert-danger';
            break;
        case 'success':
            alertClass = 'alert-success';
            break;
        case 'info':
            alertClass = 'alert-info';
            break;
    }

    return (
        <div className={`alert ${alertClass}`} role="alert">
            {children}
        </div>
    );
}
