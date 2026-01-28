/// <reference types="cypress" />

// Task Management App - Visitor and Registration E2E Tests
// Covers: Visitor (Unauthenticated) Tests, User Registration Tests

describe("Visitor (Unauthenticated) Tests", () => {
  it("1.1: Homepage Access", () => {
    cy.visit("http://localhost:5173");
    cy.contains("Task Management System").should("be.visible");
    cy.contains("Get Started").should("be.visible");
    cy.contains("authentication", { matchCase: false }).should("not.exist");
  });

  it("1.2: Login Page Access", () => {
    cy.visit("http://localhost:5173");
    cy.contains(/login/i).click();
    cy.url().should("include", "/login");
    cy.get("input[type=email]").should("be.visible");
    cy.get("input[type=password]").should("be.visible");
    cy.contains(/sign in/i).should("be.visible");
    cy.contains(/register/i).should("be.visible");
  });

  it("1.3: Register Page Access", () => {
    cy.visit("http://localhost:5173/login");
    cy.contains(/register/i).click();
    cy.url().should("include", "/register");
    cy.get("input[name=firstName]").should("be.visible");
    cy.get("input[name=lastName]").should("be.visible");
    cy.get("input[type=email]").should("be.visible");
    cy.get("input[type=password]").should("be.visible");
    cy.contains(/create account/i).should("be.visible");
    cy.contains(/login/i).should("be.visible");
  });

  it("1.4: Protected Route Redirect", () => {
    cy.visit("http://localhost:5173/dashboard", { failOnStatusCode: false });
    cy.url().should("include", "/login");
    cy.contains(/login/i).should("be.visible");
  });

  it("1.5: Admin Route Protection", () => {
    cy.visit("http://localhost:5173/admin", { failOnStatusCode: false });
    cy.url().should("include", "/login");
    cy.contains(/login/i).should("be.visible");
  });

  it("1.6: 404 Page", () => {
    cy.visit("http://localhost:5173/invalid-route-xyz", {
      failOnStatusCode: false,
    });
    cy.contains("404").should("be.visible");
    cy.contains(/go home/i).should("be.visible");
    cy.contains(/sign in/i).should("not.exist");
  });
});

describe("User Registration Tests", () => {
  it("2.1: Successful Registration", () => {
    cy.visit("http://localhost:5173/register");
    cy.get("input[name=firstName]").type("Test");
    cy.get("input[name=lastName]").type("User");
    cy.get("input[type=email]").type("testuser+" + Date.now() + "@example.com");
    cy.get("input[type=password]").type("Test123!");
    cy.contains(/create account/i).click();
    cy.url().should("include", "/dashboard");
    cy.window().its("localStorage.token").should("exist");
    cy.contains(/dashboard/i).should("be.visible");
  });

  it("2.2: Duplicate Email Validation", () => {
    cy.visit("http://localhost:5173/register");
    cy.get("input[name=firstName]").type("John");
    cy.get("input[name=lastName]").type("Doe");
    cy.get("input[type=email]").type("john.doe@example.com");
    cy.get("input[type=password]").type("User123!");
    cy.contains(/create account/i).click();
    cy.contains(/already exists|duplicate/i).should("be.visible");
    cy.url().should("include", "/register");
  });

  it("2.3: Password Validation", () => {
    cy.visit("http://localhost:5173/register");
    cy.get("input[name=firstName]").type("Short");
    cy.get("input[name=lastName]").type("Pwd");
    cy.get("input[type=email]").type("shortpwd@example.com");
    cy.get("input[type=password]").type("123");
    cy.contains(/create account/i).click();
    cy.contains(/minlength|password/i).should("be.visible");
  });
});
