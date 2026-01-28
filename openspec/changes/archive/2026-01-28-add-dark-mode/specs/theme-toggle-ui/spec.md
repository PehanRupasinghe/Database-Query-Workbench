## ADDED Requirements

### Requirement: Theme Toggle Control
The system SHALL provide a UI control that allows users to toggle between light and dark themes.

#### Scenario: Display theme toggle in main form
- **WHEN** the main form is displayed
- **THEN** a theme toggle control SHALL be visible and accessible to the user

#### Scenario: Toggle from light to dark
- **WHEN** user clicks the theme toggle control while light theme is active
- **THEN** the system SHALL switch to dark theme

#### Scenario: Toggle from dark to light
- **WHEN** user clicks the theme toggle control while dark theme is active
- **THEN** the system SHALL switch to light theme

### Requirement: Current Theme Indication
The system SHALL visually indicate which theme is currently active in the toggle control.

#### Scenario: Show light theme is active
- **WHEN** light theme is active
- **THEN** the toggle control SHALL visually indicate that light theme is selected

#### Scenario: Show dark theme is active
- **WHEN** dark theme is active
- **THEN** the toggle control SHALL visually indicate that dark theme is selected

### Requirement: Theme Toggle Accessibility
The system SHALL make the theme toggle control keyboard accessible and provide appropriate tooltips.

#### Scenario: Toggle theme via keyboard
- **WHEN** user presses the theme toggle keyboard shortcut
- **THEN** the system SHALL switch to the alternate theme

#### Scenario: Display tooltip on hover
- **WHEN** user hovers over the theme toggle control
- **THEN** a tooltip SHALL display explaining the current theme and toggle action

### Requirement: Theme Toggle Placement
The system SHALL place the theme toggle control in a consistent, easily discoverable location.

#### Scenario: Toggle in main toolbar or menu
- **WHEN** user opens the application
- **THEN** the theme toggle control SHALL be visible in the main toolbar or menu bar

#### Scenario: Toggle remains accessible across forms
- **WHEN** user navigates to different forms
- **THEN** the theme toggle control SHALL remain accessible or the theme change SHALL apply immediately

### Requirement: Theme Toggle Feedback
The system SHALL provide immediate visual feedback when the theme toggle is activated.

#### Scenario: Toggle provides immediate feedback
- **WHEN** user activates the theme toggle
- **THEN** the UI SHALL begin transitioning to the new theme within 100 milliseconds

#### Scenario: Toggle state reflects current theme
- **WHEN** theme changes from any source
- **THEN** the toggle control state SHALL update to reflect the new theme
