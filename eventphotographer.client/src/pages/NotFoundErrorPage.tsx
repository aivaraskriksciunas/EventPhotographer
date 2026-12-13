import { Link } from 'react-router';

export default function NotFoundErrorPage() {
    return (
        <div>
            404 - the page you are looking for does not exist.{' '}
            <Link to="/">Go back home</Link>
        </div>
    );
}
