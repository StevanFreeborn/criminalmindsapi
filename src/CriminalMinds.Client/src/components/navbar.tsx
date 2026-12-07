import { Container, Nav, Navbar } from 'react-bootstrap';
import { NavLink } from 'react-router-dom';

export default function NavBar() {
  return (
    <Navbar
      expand='sm'
      variant='light'
    >
      <Container
        fluid
        className='mt-2'
      >
        <Navbar.Brand
          href='/'
          className='p-0 my-auto'
        >
          <img
            src='/favicon.svg'
            alt='logo'
            width='60'
            height='100%'
          />
        </Navbar.Brand>

        <Navbar.Toggle aria-controls='basic-navbar-nav' />

        <Navbar.Collapse>
          <Nav className='ms-auto'>
            <NavLink
              to='/'
              className='nav-link link-dark'
            >
              Home
            </NavLink>

            <NavLink
              to='/seasons'
              className='nav-link link-dark'
            >
              Seasons
            </NavLink>

            <NavLink
              to='/about'
              className='nav-link link-dark'
            >
              About
            </NavLink>

            <a
              href='/docs'
              rel='noreferrer'
              target='_blank'
              className='nav-link link-dark'
            >
              Documentation
            </a>
          </Nav>
        </Navbar.Collapse>
      </Container>
    </Navbar>
  );
}
