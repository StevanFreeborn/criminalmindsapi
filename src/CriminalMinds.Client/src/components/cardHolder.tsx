import type { ReactNode } from 'react';
import { Container, Row } from 'react-bootstrap';

type CardHolderProps = {
  children: ReactNode;
};

export default function CardHolder({ children }: CardHolderProps) {
  return (
    <Container
      fluid
      className='bg-dark'
    >
      <Row className='d-flex flex-row justify-content-center align-items-center pt-5 pb-3'>
        {children}
      </Row>
    </Container>
  );
}
