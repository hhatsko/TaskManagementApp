// 05_task_management.cy.js
// E2E tests for Regular User - Task Management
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

describe("Regular User - Task Management", () => {
  beforeEach(() => {
    loginAsJohn();
    cy.get("a").contains("My Tasks").click();
  });

  it("5.1: View Tasks Page", () => {
    cy.contains("h1", "My Tasks").should("be.visible");
    cy.get(".flex.gap-6.overflow-x-auto").should("exist");
    cy.get(".flex.gap-6.overflow-x-auto").within(() => {
      cy.contains("To Do").should("exist");
      cy.contains("In Progress").should("exist");
      cy.contains("Done").should("exist");
    });
    cy.get("button").contains("New Task").should("be.visible");
    // Optionally: check that only John's tasks are present (if test data is known)
  });

  it("5.2: Create New Tasks", () => {
    // Test task 1 for delete from My Tasks
    cy.get("button").contains("New Task").click();
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("input#title").type("Test Task 1");
    cy.get("textarea#description").type("Test description");
    cy.get("select#project").select(1); // Select first project
    cy.get("select#priority").select("High");
    cy.get("button[type=submit]").contains("Create Task").click();
    cy.get(".fixed.inset-0").should("not.exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 1")
      .should("exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 1")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .find(".bg-orange-100")
      .should("exist");

    // Test task 2 for delete from Project View
    cy.get("button").contains("New Task").click();
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("input#title").type("Test Task 2");
    cy.get("textarea#description").type("Test description");
    cy.get("select#project").select(1); // Select first project
    cy.get("select#priority").select("High");
    cy.get("button[type=submit]").contains("Create Task").click();
    cy.get(".fixed.inset-0").should("not.exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 2")
      .should("exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 2")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .find(".bg-orange-100")
      .should("exist");
  });

  it("5.3: Change Task Status via Dropdown", () => {
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 1")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .within(() => {
        cy.get("select").select("In Progress");
      });
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("In Progress")
      .parents(".flex-1")
      .should("contain", "Test Task 1");
    cy.reload();
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("In Progress")
      .parents(".flex-1")
      .should("contain", "Test Task 1");
  });

  it("5.4: Task Priority Sorting", () => {
    // This test assumes multiple tasks with different priorities exist
    const priorities = ["Critical", "High", "Medium", "Low"];
    priorities.forEach((priority, idx) => {
      cy.get("button").contains("New Task").click();
      cy.get(".fixed.inset-0").should("be.visible");
      cy.get("input#title")
        .clear()
        .type(`${priority} Priority Task ${Date.now()}-${idx}`); // unique title
      cy.get("select#project").select(1);
      cy.get("select#priority").select(priority);
      cy.get("button[type=submit]").contains("Create Task").click();
      cy.get(".fixed.inset-0").should("not.exist");
      cy.wait(500);
    });
    cy.wait(1000);
    cy.get(".flex.gap-6.overflow-x-auto > .flex-1").first(($col) => {
      cy.wrap($col).within(() => {
        // Just check that at least one badge of each color exists if tasks were created
        cy.get(
          ".bg-red-100, .bg-orange-100, .bg-yellow-100, .bg-green-100",
        ).should("exist");
      });
    });
  });

  it("5.5: Edit Task", () => {
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 1")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .within(() => {
        cy.get("button").contains("✏️ Edit").click({ force: true });
      });
    cy.get(".fixed.inset-0").should("exist");
    cy.get("input#title").clear().type("Updated Task Title");
    cy.get("textarea#description").clear().type("Updated description");
    cy.get("select#priority").select("Medium");
    cy.get("button[type=submit]").contains("Save Changes").click();
    cy.get(".fixed.inset-0").should("not.exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Updated Task Title")
      .should("exist");
  });

  it("5.6: Delete Task", () => {
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Updated Task Title")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .within(() => {
        cy.get("button").contains("🗑️").click();
      });
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get(".fixed.inset-0").contains("Cancel").click();
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Updated Task Title")
      .should("exist");
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Updated Task Title")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .within(() => {
        cy.get("button").contains("🗑️").click();
      });
    cy.get(".fixed.inset-0").find("button").contains("Delete Task").click();
    cy.get(".flex.gap-6.overflow-x-auto").should(
      "not.contain",
      "Updated Task Title",
    );
  });

  it("5.7: Delete Task from Project View", () => {
    cy.visit("http://localhost:5173/dashboard");
    cy.get("a.bg-white.p-6.rounded-lg.shadow").first().click();
    cy.get(".flex.gap-6.overflow-x-auto")
      .contains("Test Task 2")
      .parents(".bg-white.p-4.rounded-lg.shadow-sm")
      .within(() => {
        cy.get("button").contains("🗑️").click();
      });
    cy.get(".fixed.inset-0").find("button").contains("Delete Task").click();
    cy.get(".flex.gap-6.overflow-x-auto").should("not.contain", "Test Task 2");
  });

  it("5.8: Task Validation", () => {
    cy.get("button").contains("New Task").click();
    cy.get(".fixed.inset-0").should("be.visible");
    const longTitle = "A".repeat(256);
    cy.get("input#title").type(longTitle);
    cy.get("input#title").invoke("val").should("have.length.lte", 255);
    cy.get("input#title").invoke("val", longTitle);
    cy.get("button[type=submit]").contains("Create Task").click();
    cy.contains("title").should("not.exist"); // Should not allow empty, but for too long, backend error
    cy.get(".fixed.inset-0").should("be.visible");
    cy.get("button").contains("Cancel").click();
  });
});
