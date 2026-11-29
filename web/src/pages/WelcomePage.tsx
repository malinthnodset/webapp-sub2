// WelcomePage — the first page logged-out users see. React version of Views/Welcome/Index.cshtml in Subapp 1.

import { Link, Navigate } from 'react-router';
import { useAuth } from '../context/useAuth';
import './WelcomePage.css';

export default function WelcomePage() {
  const { user } = useAuth();

  // Already logged in → go straight to the dashboard (like WelcomeController in Subapp 1)
  if (user) return <Navigate to="/dashboard" replace />;

  return (
    <section className="welcome">
      <h1>Welcome to Study Buddy</h1>

      <p className="welcome__intro">
        Study Buddy turns revision into a game. Take quizzes on your course material,
        track your results, and earn new furniture to decorate your cat's room.
      </p>

      <ul className="welcome__features">
        <li>The more you learn, the meower it gets!</li>
        <li>PS. dont meow in real life, meow</li>
      </ul>

      <div className="welcome__actions">
        <Link to="/register" className="btn btn-primary">Register</Link>
        <Link to="/login" className="btn btn-outline-dark">Log in</Link>
      </div>
    </section>
  );
}