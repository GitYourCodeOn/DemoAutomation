Feature: Contact us
  As a shopper
  I want to send a message from the contact page
  So that I can ask about stores and orders

  Scenario: Contact form submits successfully
    Given I navigate to the contact us page
    When I send a contact message
    Then I see a contact success message
