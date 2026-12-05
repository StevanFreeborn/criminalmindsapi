import { Col, Container, Row } from 'react-bootstrap';
import { Envelope, Github, Globe } from 'react-bootstrap-icons';

export default function Footer() {
  return (
    <footer className='mt-auto py-3'>
      <Container fluid>
        <hr />

        <Row>
          <Col className='text-start'>
            <span>
              <span className='highlight'>criminal</span>mindsapi &#169; 2026
            </span>
          </Col>

          <Col className='text-end'>
            <a
              className='text-dark m-1'
              href='https://github.com/StevanFreeborn/criminalmindsapi'
              target='_blank'
              rel='noreferrer'
              aria-label='GitHub repository'
            >
              <Github size={25} />
            </a>

            <a
              className='text-dark m-1'
              href='https://stevanfreeborn.com'
              target='_blank'
              rel='noreferrer'
              aria-label='Personal website'
            >
              <Globe size={25} />
            </a>

            <a
              className='text-dark m-1'
              href='mailto:stevan.freeborn@gmail.com'
              target='_blank'
              rel='noreferrer'
              aria-label='Email'
            >
              <Envelope size={25} />
            </a>
          </Col>
        </Row>
      </Container>
    </footer>
  );
}
