## ADDED Requirements

### Requirement: Dark Theme Background Colors
The system SHALL define dark background colors for all UI elements that provide sufficient contrast and reduce eye strain.

#### Scenario: Main form dark background
- **WHEN** dark theme is active
- **THEN** main forms SHALL use a dark background color (approximately #1E1E1E to #2D2D30)

#### Scenario: Control dark backgrounds
- **WHEN** dark theme is active
- **THEN** text boxes, list boxes, and data grids SHALL use slightly lighter dark backgrounds (#252526 to #3E3E42) for contrast

#### Scenario: Menu and toolbar dark backgrounds
- **WHEN** dark theme is active
- **THEN** menus, toolbars, and status bars SHALL use dark backgrounds consistent with the main form

### Requirement: Dark Theme Foreground Colors
The system SHALL define light foreground colors for dark theme that ensure text readability.

#### Scenario: Primary text color
- **WHEN** dark theme is active
- **THEN** primary text SHALL use a light color (#CCCCCC to #FFFFFF) with at least 7:1 contrast ratio

#### Scenario: Secondary text color
- **WHEN** dark theme is active
- **THEN** secondary text and labels SHALL use a slightly dimmed light color (#999999 to #BBBBBB)

#### Scenario: Disabled text color
- **WHEN** dark theme is active and controls are disabled
- **THEN** disabled text SHALL use a darker gray (#666666) to indicate inactive state

### Requirement: Dark Theme Syntax Highlighting
The system SHALL define syntax highlighting colors for the query editor that work well on dark backgrounds.

#### Scenario: SQL keywords in dark theme
- **WHEN** dark theme is active
- **THEN** SQL keywords SHALL be highlighted in a distinct light color (e.g., #569CD6 for blue)

#### Scenario: SQL strings in dark theme
- **WHEN** dark theme is active
- **THEN** SQL string literals SHALL be highlighted in a warm color (e.g., #CE9178 for orange)

#### Scenario: SQL comments in dark theme
- **WHEN** dark theme is active
- **THEN** SQL comments SHALL be highlighted in a muted green color (e.g., #6A9955)

#### Scenario: SQL numbers in dark theme
- **WHEN** dark theme is active
- **THEN** SQL numeric literals SHALL be highlighted in a distinct color (e.g., #B5CEA8 for light green)

### Requirement: Dark Theme Border and Accent Colors
The system SHALL define border and accent colors for dark theme that provide subtle visual separation.

#### Scenario: Control borders in dark theme
- **WHEN** dark theme is active
- **THEN** control borders SHALL use a slightly lighter color (#3F3F46) to provide subtle definition

#### Scenario: Focus indicators in dark theme
- **WHEN** dark theme is active and a control has focus
- **THEN** focus indicators SHALL use a bright accent color (#007ACC) for visibility

#### Scenario: Selection highlights in dark theme
- **WHEN** dark theme is active and text is selected
- **THEN** selection SHALL use a semi-transparent blue highlight (#264F78)

### Requirement: Dark Theme Status Colors
The system SHALL define status indicator colors (success, warning, error) that work on dark backgrounds.

#### Scenario: Success indicators in dark theme
- **WHEN** dark theme is active and showing success status
- **THEN** success indicators SHALL use a visible green (#4EC9B0 or #73C991)

#### Scenario: Warning indicators in dark theme
- **WHEN** dark theme is active and showing warning status
- **THEN** warning indicators SHALL use a visible yellow/amber (#CCA700 or #D7BA7D)

#### Scenario: Error indicators in dark theme
- **WHEN** dark theme is active and showing error status
- **THEN** error indicators SHALL use a visible red (#F48771 or #F14C4C)

### Requirement: Color Accessibility Standards
The system SHALL ensure all dark theme color combinations meet WCAG AA accessibility standards for contrast.

#### Scenario: Text contrast meets WCAG AA
- **WHEN** dark theme is active
- **THEN** all text colors SHALL have a contrast ratio of at least 4.5:1 against their backgrounds

#### Scenario: Interactive elements contrast meets WCAG AA
- **WHEN** dark theme is active
- **THEN** interactive elements SHALL have a contrast ratio of at least 3:1 for their boundaries
