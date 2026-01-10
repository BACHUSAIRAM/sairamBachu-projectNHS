Feature: Site search
  As a Northumbria foundation user
  I want to search the public website and see results

  Scenario Outline: Search returns results
    Given I am on the Northumbria homepage
    When I search for "<term>"
    Then results are returned

  Examples:
    | term         |
    | covid        |
    | appointments |

  Scenario: Capture full page screenshot after search
    Given I am on the Northumbria homepage
    When I search for "covid"
    Then results are returned
    And I capture a full page screenshot

  Scenario: Capture search input element screenshot
    Given I am on the Northumbria homepage
    When I search for "appointments"
    Then results are returned
    And I capture the search input screenshot

  Scenario: Capture page snapshot (HTML)
    Given I am on the Northumbria homepage
    When I search for "covid"
    Then results are returned
    And I capture a page snapshot

  Scenario: Capture screenshot to buffer
    Given I am on the Northumbria homepage
    When I search for "appointments"
    Then results are returned
    And I capture a screenshot buffer

  Scenario: Validate page URL after navigation
    Given I am on the Northumbria homepage
    Then the page URL should contain "northumbria.nhs.uk"

  Scenario: Emulate pan gesture on search input
    Given I am on the Northumbria homepage
    When I pan the search input by 100 50
    Then the pan gesture should have been applied
    When I search for "covid"
    Then results are returned

  Scenario: Emulate pinch gesture on search input
    Given I am on the Northumbria homepage
    When I pinch the search input
    Then the pinch gesture should have been applied
    When I search for "appointments"
    Then results are returned

  Scenario: Comprehensive search test with all validations
    Given I am on the Northumbria homepage
    When I search for "health"
    Then results are returned
    And I capture a full page screenshot
    And I capture the search input screenshot
    And I capture a page snapshot
    And I capture a screenshot buffer