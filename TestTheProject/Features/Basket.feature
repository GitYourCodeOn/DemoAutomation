Feature: Basket
  As a shopper
  I want to remove an item from my basket
  So that I can see the basket is empty

  Background:
    Given an item has been added to the cart

  Scenario: Shopping cart items can be deleted
    Given an item exists in my basket
    And I am able to see the delete button
    When I select the delete button
    Then the banner must display that the shopping cart is empty
