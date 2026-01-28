/// <reference types="cypress" />

describe("User Login Tests", () => {
  it("3.1: Successful Login (Regular User)", () => {
    cy.visit("http://localhost:5173/login");
    cy.get("input[type=email]").type("john.doe@example.com");
    cy.get("input[type=password]").type("User123!");
    cy.get("button").contains("Sign in").click();
    cy.url().should("include", "/dashboard");
    cy.contains("John Doe").should("be.visible");
    cy.contains("My Projects").should("be.visible");
    cy.contains(/admin/i).should("not.exist");
  });

  it("3.2: Successful Login (Admin User)", () => {
    cy.visit("http://localhost:5173/login");
    cy.get("input[type=email]").type("admin@taskapp.com");
    cy.get("input[type=password]").type("Admin123!");
    cy.get("button").contains("Sign in").click();
    cy.url().should("include", "/dashboard");
    cy.contains(/admin/i).should("be.visible");
    cy.contains(/admin panel/i).should("be.visible");
    cy.contains("My Projects").should("be.visible");
  });

  it("3.3: Invalid Credentials", () => {
    cy.visit("http://localhost:5173/login");
    cy.get("input[type=email]").type("john.doe@example.com");
    cy.get("input[type=password]").type("WrongPassword!");
    cy.get("button").contains("Sign in").click();
    cy.contains(/invalid email|invalid password/i, { matchCase: false }).should(
      "be.visible",
    );
    cy.url().should("include", "/login");
  });

  it("3.4: Session Persistence", () => {
    cy.visit("http://localhost:5173/login");
    cy.get("input[type=email]").type("john.doe@example.com");
    cy.get("input[type=password]").type("User123!");
    cy.get("button").contains("Sign in").click();
    cy.url().should("include", "/dashboard");
    cy.contains("John Doe").should("be.visible");
    cy.reload();
    cy.url().should("include", "/dashboard");
    cy.contains("John Doe").should("be.visible");
    cy.window().its("localStorage.token").should("exist");
  });
});
