Feature: Site search
  As a Northumbria foundation user
  I want to search the public website and see results

  # Functional testing scenario outline: exercises core search functionality and captures artifacts
  @NHS-101 @Functional
  Scenario Outline: Functional - Search returns results and capture artifacts
    Given I am on the Northumbria homepage
     Then the page URL should contain "northumbria.nhs.uk"
    When I search for "<term>"
    And I accept cookies if prompted
    Then results are returned

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |

  # Accessibility-focused scenario: verifies features important to blind users and captures artifacts.
  @NHS-102 @Accessibility
  Scenario Outline: Accessibility - Search accessibility validations
    Given I open the Northumbria NHS homepage
    When I enter "<term>" into the site search and submit
    Then results are returned
    Then the page should meet screen reader accessibility requirements

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |

  # Keyboard-only scenario: verifies keyboard access to hero search input
  @NHS-103 @Accessibility @Keyboard
  Scenario Outline: Keyboard-only - Search via keyboard navigation
    Given I open the Northumbria NHS homepage
    And I accept cookies if prompted
    When I navigate to the search field using the keyboard (Tab)
    And I enter "<term>" into the site search and submit using the Enter key
    Then results are returned

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |

  
  # Mouse-based scenario: verifies site is usable with typical mouse interactions
  @NHS-104 @Usability @Mouse
  Scenario Outline: Mouse-based - Search via mouse interactions
    Given I open the Northumbria NHS homepage
    When I navigate to the search field using the mouse (click)
    And I enter "<term>" into the site search and submit using the mouse
    Then results are returned
    And I should see results corresponding to the entered term
    And the search input was interactable and the submit control was clickable

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |

  # Performance testing scenario: verifies page load times and response times meet NHS Digital performance standards
  @NHS-105 @Performance @NonFunctional
  Scenario Outline: Performance - Search performance meets NHS standards
    Given I am on the Northumbria homepage
    When I measure the page load performance
    Then the page load time should be less than 3 seconds
    When I search for "<term>"
    And I measure the search response performance
    Then the search response time should be less than 2 seconds
    Then the results page should load within acceptable time
    And the page should have optimal resource loading metrics
    And the performance metrics should be logged for monitoring

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |
      | emergency    |
      | vaccination  |

  # Contrast testing scenario: validates color contrast ratios meet WCAG 2.1 AA standards (4.5:1 for normal text, 3:1 for large text)
  @NHS-106 @Accessibility @Contrast @WCAG
  Scenario Outline: Contrast - Color contrast meets WCAG 2.1 AA standards
    Given I am on the Northumbria homepage
    When I analyze the color contrast of the page
    Then all text elements should meet WCAG 2.1 AA contrast requirements
    And the contrast ratio for normal text should be at least 4.5:1
    And the contrast ratio for large text should be at least 3:1
    And interactive elements should have sufficient contrast
    When I search for "<term>"
    Then the search results page should meet contrast requirements
    And all result headings should have sufficient contrast
    And all result descriptions should have sufficient contrast
    And navigation links should meet contrast standards
    And the contrast analysis should be logged with detailed results

    Examples:
      | term         |
      | covid        |
      | appointments |
      | health       |