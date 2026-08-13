Feature: Product search
  As a shopper
  I want to search for a product
  So that I can find items that match my budget and style

  Scenario: Search results match the search term
    Given I have navigated to the products page
    When I search for 'Dress'
    Then I should see searched products that match Dress
