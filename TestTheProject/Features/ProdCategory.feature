Feature: Product category
  As a shopper
  I want to open the Women Dress category
  So that I only see dresses from that collection

  Scenario: Women dress category is displayed
    Given I am on the shop homepage
    When I open the Women Dress category
    Then the category heading shows Women Dress products
