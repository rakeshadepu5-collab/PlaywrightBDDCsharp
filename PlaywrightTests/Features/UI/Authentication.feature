Feature: User Authentication
    As a user of the nopCommerce demo site
    I want to be able to register and login
    So that I can access my account

Background:
    Given I am on the nopCommerce home page

@Debug @Smoke @HappyPath @Authentication
Scenario: User registers successfully with valid data
    When I open the registration page
    And I register with the following details:
        | Field      | Value           |
        | FirstName  | Heba            |
        | LastName   | QA              |
        | Password   | StrongPass!123  |
    Then I should see the success message "Your registration completed"
    When I click continue after registration
    Then I should see the "My account" link visible
    And the user credentials should be saved for future tests

@Smoke @HappyPath @Authentication
Scenario: User logs in with valid credentials
    Given a registered user exists
    When I open the login page
    And I login with the saved credentials
    Then I should see the "My account" link visible
    And the login should succeed

@Regression @Negative @Authentication
Scenario: User login fails with invalid password
    Given a registered user exists
    When I open the login page
    And I login with the saved email and wrong password
    Then I should see a login error message
    And the error message should contain "Login was unsuccessful"
    And the "My account" link should not be visible

@Regression @Negative @Authentication
Scenario: Registration fails when using an existing email
    Given a registered user exists
    When I open the registration page
    And I register with the saved email and password
    Then I should see a validation error message
    And the error message should contain "The specified email already exists"

@Regression @Negative @Authentication @Validation
Scenario: Login validation with empty fields
    When I open the login page
    And I login with empty email and password
    Then I should see an email validation error
    And the email error should contain "Email is required"

