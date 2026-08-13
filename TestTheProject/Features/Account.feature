Feature: Account
  As a shopper
  I want to register a new account
  So that I can check out with my own details

  Background:
    Given I navigate to the Sign in page

  Scenario: Valid signup details open the account information form
    When I enter a unique name and email on registration
    And I select create account
    Then the account information form is displayed

  Scenario: Existing email address is rejected
    When I enter a unique name and email on registration
    And I select create account
    And I populate all required fields and click create account
    And I return to signup with the same email
    Then I see an existing email error

  Scenario: Completing required fields creates the account
    When I enter a unique name and email on registration
    And I select create account
    And I populate all required fields and click create account
    Then an account will be created successfully
