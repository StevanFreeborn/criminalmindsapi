import { Col, Container, Row } from 'react-bootstrap';

import AboutSection from '../components/aboutSection';
import { aboutSections } from '../constants';

export default function About() {
  return (
    <Container>
      <Row>
        <Col>
          <h1 className='text-center py-4'>Wheels up...</h1>
        </Col>
      </Row>

      {aboutSections.map(section => (
        <AboutSection
          section={section}
          key={section.header}
        />
      ))}
    </Container>
  );
}
