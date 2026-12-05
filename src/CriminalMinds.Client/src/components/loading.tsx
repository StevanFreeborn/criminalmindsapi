import { Col, Container, Row } from 'react-bootstrap';

export default function Loading() {
  return (
    <Container className='m-auto'>
      <Row>
        <Col className='text-center'>
          <div
            className='spinner-border'
            role='status'
            aria-label='Loading'
            style={{ color: '#912718' }}
          />

          <div className='mt-2'>Loading...</div>
        </Col>
      </Row>
    </Container>
  );
}
