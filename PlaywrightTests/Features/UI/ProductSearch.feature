Feature: Product Search
    As a customer of the nopCommerce demo site
    I want to search for products
    So that I can find items I'm interested in purchasing

Background:
    Given I am on the nopCommerce home page

@Smoke @HappyPath @Search
Scenario: Search for product with exact match
    When I search for "Build your own computer"
    Then I should see the product "Build your own computer" in the results
    And the product should be present in the search results

@Regression @Search
Scenario: Search with no matches returns empty results
    When I search for "this_product_does_not_exist_12345"
    Then I should see 0 products in the results

@Regression @Negative @Search @Validation
Scenario: Search with empty query shows validation message
    When I search for an empty query
    Then I should see a search validation error message

