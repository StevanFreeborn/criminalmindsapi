import { Button, Col, Container, Row } from 'react-bootstrap';

type LoadingErrorProps = {
  message: string;
  handleClick: () => void;
};

export default function LoadingError({ message, handleClick }: LoadingErrorProps) {
  return (
    <Container className='my-auto'>
      <Row>
        <Col className='text-center'>
          <p>{message}</p>

          <Button
            className='btn-cta'
            onClick={handleClick}
          >
            Try again
          </Button>
        </Col>
      </Row>
    </Container>
  );
}
