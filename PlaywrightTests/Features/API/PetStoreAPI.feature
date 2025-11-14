@API @PetStore @Smoke
Feature: PetStore API Testing
    As an API consumer
    I want to test the PetStore API
    So that I can verify it works correctly

Background:
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"

@Debug @API @POST
Scenario: Create a new pet with inline JSON
    When I set request body to:
        """
        {
            "id": 0,
            "name": "Buddy",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "name"
    And the response JSON at "name" should be "Buddy"
    And the response JSON at "status" should be "available"
    When I save the response JSON at "id" as "petId"
    Then I print the saved variable "petId"

@API @POST @FileInput
Scenario: Create a new pet from JSON file
    When I set request body from file "TestData/CreatePet.json"
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Fluffy"
    And the response JSON at "category.name" should be "Dogs"
    And the response JSON should have "photoUrls"
    And the response JSON at "tags[0].name" should be "friendly"
    When I save the response JSON at "id" as "createdPetId"
    And I print the response body

@API @POST @TableInput
Scenario: Create a new pet using table data
    When I set request body from table:
        | Key    | Value      |
        | id     | 0          |
        | name   | Max        |
        | status | available  |
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Max"

@API @GET @QueryParams
Scenario: Find pets by status
    Given I set query parameter "status" to "available"
    When I send a "GET" request to "/pet/findByStatus"
    Then the response status code should be 200
    And the response JSON array should not be empty
    And I print the response body

@API @GET @PathParams
Scenario: Get pet by ID
    When I send a "GET" request to "/pet/1"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "name"
    And the response JSON at "id" should be "1"

@API @PUT @Update
Scenario: Update an existing pet
    # First create a pet
    When I set request body to:
        """
        {
            "id": 999,
            "name": "Original Name",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    And the response status code should be 200
    When I save the response JSON at "id" as "petId"
    # Now update it
    And I set request body to:
        """
        {
            "id": {petId},
            "name": "Updated Name",
            "status": "sold"
        }
        """
    And I send a "PUT" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Updated Name"
    And the response JSON at "status" should be "sold"

@API @DELETE
Scenario: Delete a pet
    # First create a pet to delete
    When I set request body to:
        """
        {
            "id": 888,
            "name": "ToBeDeleted",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    And the response status code should be 200
    When I save the response JSON at "id" as "petToDelete"
    # Now delete it
    And I send a "DELETE" request to "/pet/{petToDelete}"
    Then the response status code should be 200

@API @Negative @NotFound
Scenario: Get non-existent pet returns 404
    When I send a "GET" request to "/pet/999999999"
    Then the response status code should be 404

@API @Validation @StatusCode
Scenario: Various status code validations
    When I send a "GET" request to "/pet/1"
    Then the response status code should be 200
    And the response status code should not be 404
    And the response status code should be between 200 and 299

@API @Validation @ResponseBody
Scenario: Response body validations
    When I set request body to:
        """
        {
            "id": 777,
            "name": "TestPet",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response body should contain "TestPet"
    And the response body should contain "available"
    And the response body should not contain "NonExistentText"
    And the response body should not be empty
    And the response body should match regex "\"name\":\s*\"TestPet\""

@API @Validation @JSONPath
Scenario: JSON path validations
    When I send a "GET" request to "/pet/1"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "name"
    And the response JSON should have "status"
    And the response JSON at "id" should not be null
    And the response JSON at "name" should not be null

@API @Validation @Numbers
Scenario: Numeric validations
    When I set request body to:
        """
        {
            "id": 100,
            "name": "NumericTest",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "id" should be greater than 0
    And the response JSON at "id" should be greater than 99
    And the response JSON at "id" should be less than 200

@API @Validation @Arrays
Scenario: Array validations
    Given I set query parameter "status" to "available"
    When I send a "GET" request to "/pet/findByStatus"
    Then the response status code should be 200
    And the response JSON array should not be empty

@API @Store @Order
Scenario: Create a store order from file
    When I set request body from file "TestData/CreateOrder.json"
    And I send a "POST" request to "/store/order"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "petId"
    And the response JSON at "status" should be "placed"
    When I save the response JSON at "id" as "orderId"
    And I print the saved variable "orderId"

@API @Store @Inventory
Scenario: Get store inventory
    When I send a "GET" request to "/store/inventory"
    Then the response status code should be 200
    And the response body should not be empty

@API @User @Create
Scenario: Create a new user from file
    When I set request body from file "TestData/CreateUser.json"
    And I send a "POST" request to "/user"
    Then the response status code should be 200

@API @User @Login
Scenario: User login with query parameters
    Given I set query parameter "username" to "testuser123"
    And I set query parameter "password" to "password123"
    When I send a "GET" request to "/user/login"
    Then the response status code should be 200
    And the response body should contain "logged in user session"

@API @Headers
Scenario: Response header validation
    When I send a "GET" request to "/pet/1"
    Then the response status code should be 200
    And the response header "Content-Type" should exist
    And the response header "Content-Type" should contain "application/json"

@API @E2E @CompleteFlow
Scenario: Complete E2E flow - Create, Read, Update, Delete
    # CREATE
    When I set request body to:
        """
        {
            "id": 12345,
            "name": "E2E Test Pet",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    When I save the response JSON at "id" as "e2ePetId"
    
    # READ
    When I send a "GET" request to "/pet/{e2ePetId}"
    Then the response status code should be 200
    And the response JSON at "name" should be "E2E Test Pet"
    
    # UPDATE
    When I set request body to:
        """
        {
            "id": {e2ePetId},
            "name": "E2E Test Pet - Updated",
            "status": "sold"
        }
        """
    And I send a "PUT" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "E2E Test Pet - Updated"
    And the response JSON at "status" should be "sold"
    
    # DELETE
    When I send a "DELETE" request to "/pet/{e2ePetId}"
    Then the response status code should be 200
    
    # VERIFY DELETION
    When I send a "GET" request to "/pet/{e2ePetId}"
    Then the response status code should be 404

