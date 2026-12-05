import { Col, Row } from 'react-bootstrap';

import type { AboutSectionContent } from '../types';

interface AboutSectionProps {
  section: AboutSectionContent;
}

export default function AboutSection({ section }: AboutSectionProps) {
  return (
    <Row className="my-2">
      <Col>
        <h4 className="highlight">{section.header}</h4>

        <hr />

        <p>{section.description}</p>
      </Col>
    </Row>
  );
}
