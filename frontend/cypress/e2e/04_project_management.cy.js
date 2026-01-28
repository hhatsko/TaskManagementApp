// 04_project_management.cy.js
// E2E tests for Regular User - Project Management
// User: john.doe@example.com / User123!

const USER_EMAIL = "john.doe@example.com";
const USER_PASSWORD = "User123!";

function loginAsJohn() {
  cy.visit("http://localhost:5173/login");
  cy.get('input[name="email"]').type(USER_EMAIL);
  cy.get('input[name="password"]').type(USER_PASSWORD);
  cy.get("button").contains("Sign in").click();
  cy.url().should("include", "/dashboard");
}

describe("Regular User - Project Management", () => {
  beforeEach(() => {
    loginAsJohn();
  });

  it("4.1: View Projects List", () => {
    cy.url().should("include", "/dashboard");
    cy.contains("h1", "My Projects").should("be.visible");
    cy.get("a.bg-white.p-6.rounded-lg.shadow").should("have.length", 2);
    cy.get("a.bg-white.p-6.rounded-lg.shadow").each(($card) => {
      cy.wrap($card).find("h3").should("exist");
      cy.wrap($card).find("p").should("exist");
      cy.wrap($card).find("div").should("contain", "Owner:");
    });
    cy.get("button").contains("New Project").should("be.visible");
  });

  it("4.2: Create New Project", () => {
    cy.get("button").contains("New Project").click();
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("input#name").type("Test Project");
    cy.get("textarea#description").type("This is a test project");
    cy.get("button[type=submit]").contains("Create Project").click();
    cy.get(".fixed.inset-0").should("not.exist");
    cy.get("a.bg-white.p-6.rounded-lg.shadow").should(
      "contain",
      "Test Project",
    );
    cy.get("a.bg-white.p-6.rounded-lg.shadow")
      .contains("Test Project")
      .parent()
      .find("div")
      .should("contain", "Owner:");
  });

  it("4.3: Project Name Validation", () => {
    cy.get("button").contains("New Project").click();
    cy.get(".fixed.inset-0").should("be.visible");
    const longName = "A".repeat(201);
    cy.get("input#name").type(longName);
    cy.get("input#name").invoke("val").should("have.length.lte", 200);
    cy.get("input#name").invoke("val", longName);
    cy.get("button[type=submit]").contains("Create Project").click();
    cy.contains("Project name is required").should("not.exist");
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("button").contains("Cancel").click();
  });

  it("4.4: View Project Detail", () => {
    cy.get("a.bg-white.p-6.rounded-lg.shadow").first().click();
    cy.url().should("match", /\/dashboard\/projects\//);
    cy.get("h1.text-2xl.font-bold").should("be.visible");
    cy.get(".text-gray-600").should("exist");
    cy.get("button").contains("Edit Project").should("be.visible");
    cy.get("button").contains("Delete Project").should("be.visible");
    cy.contains("Project Tasks").should("be.visible");
    cy.get(".flex.gap-6.overflow-x-auto").within(() => {
      cy.contains("To Do").should("exist");
      cy.contains("In Progress").should("exist");
      cy.contains("Done").should("exist");
    });
  });

  it("4.5: Edit Project", () => {
    cy.get("a.bg-white.p-6.rounded-lg.shadow").first().click();
    cy.get("button").contains("Edit Project").click();
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("input#name").clear().type("Updated Project Name");
    cy.get("textarea#description").clear().type("Updated description");
    cy.get("button[type=submit]").contains("Save Changes").click();
    cy.get(".fixed.inset-0").should("not.exist");
    cy.get("h1.text-2xl.font-bold").should("contain", "Updated Project Name");
    cy.get(".text-gray-600").should("contain", "Updated description");
  });

  it("4.6: Delete Project", () => {
    cy.get("a.bg-white.p-6.rounded-lg.shadow")
      .contains("Updated Project Name")
      .click();
    cy.get("button").contains("Delete Project").click();
    cy.get(".fixed.inset-0").should("be.visible");
    // Ensure we click the Delete Project button inside the modal only
    cy.get(".fixed.inset-0").find("button").contains("Delete Project").click();
    cy.url().should("include", "/dashboard");
    cy.get("a.bg-white.p-6.rounded-lg.shadow").should(
      "not.contain",
      "Updated Project Name",
    );
  });
});
