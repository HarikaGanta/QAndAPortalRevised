import HeaderButtons from './HeaderButtons';
import './HomePage.css';

export default function HeaderBar() {
  return (
    <header className="header-bar">
      <h1>Q&A Portal</h1>
      <HeaderButtons />
    </header>
  );
}
