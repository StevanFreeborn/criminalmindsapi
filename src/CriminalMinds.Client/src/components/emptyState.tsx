import { Container } from 'react-bootstrap';

type EmptyStateProps = {
  message: string;
};

export default function EmptyState({ message }: EmptyStateProps) {
  return (
    <Container className='text-center py-5'>
      <p className='text-muted mb-0'>{message}</p>
    </Container>
  );
}
