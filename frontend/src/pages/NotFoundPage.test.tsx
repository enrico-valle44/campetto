import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router";
import { describe, expect, it } from "vitest";

import { NotFoundPage } from "@/pages/NotFoundPage";

describe("NotFoundPage", () => {
  it("shows the not found message and a link to the home page", () => {
    // Arrange + Act: render the page inside a router
    render(
      <MemoryRouter>
        <NotFoundPage />
      </MemoryRouter>,
    );

    // Assert: heading and link
    const heading = screen.getByRole("heading", { name: "Pagina non trovata" });
    expect(heading).toBeInTheDocument();
    const link = screen.getByRole("link", { name: "Torna alla home" });
    expect(link).toHaveAttribute("href", "/");
  });
});
