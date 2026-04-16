Feature: Ecommerce User Journey
  As a customer
  I want to navigate the store and manage my cart
  So that I can prepare for a purchase

  @EndToEnd
  Scenario: Add a premium item to the shopping cart
    Given the user is on the "Home" page
    And the user is logged in as "StandardUser"
    When the user selects the "Laptop" category
    And the user adds "Gaming Laptop" to the cart
    Then the shopping cart should contain "1" item
    And the cart total should reflect the price of "Gaming Laptop"