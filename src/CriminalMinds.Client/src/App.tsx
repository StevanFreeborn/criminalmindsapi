import { Route, Routes } from 'react-router-dom';

import 'bootstrap/dist/css/bootstrap.min.css';
import './styles/app.css';

import NavBar from './components/navbar';
import Footer from './components/footer';
import Home from './pages/home';
import About from './pages/about';
import CharacterDetail from './pages/characterDetail';
import Seasons from './pages/seasons';
import SeasonDetail from './pages/seasonDetail';
import EpisodeDetail from './pages/episodeDetail';

export default function App() {
  return (
    <div className='d-flex flex-column min-vh-100'>
      <NavBar />

      <Routes>
        <Route
          path='/'
          element={<Home />}
        />
        <Route
          path='/characters/:id'
          element={<CharacterDetail />}
        />
        <Route
          path='/seasons'
          element={<Seasons />}
        />
        <Route
          path='/seasons/:number'
          element={<SeasonDetail />}
        />
        <Route
          path='/episodes/:number'
          element={<EpisodeDetail />}
        />
        <Route
          path='/about'
          element={<About />}
        />
      </Routes>

      <Footer />
    </div>
  );
}
