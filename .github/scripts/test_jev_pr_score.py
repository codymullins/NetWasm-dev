import unittest
from pathlib import Path

from jev_pr_score import validate_projects_md


class ProjectsMarkdownValidationTests(unittest.TestCase):
    def test_current_projects_file_passes(self):
        content = Path(__file__).parents[2].joinpath("Projects.md").read_text(
            encoding="utf-8"
        )
        self.assertEqual(validate_projects_md(content), [])

    def test_rejects_malformed_table_row(self):
        content = (
            "| Name | Author | Description | GitHub |\n"
            "|---|---|---|---|\n"
            "| [Example](https://example.com) | author | Description | [link](https://github.com/example/repo) |\n"
            "| Broken | row |\n"
        )
        violations = validate_projects_md(content)
        self.assertTrue(any("expected 4" in violation for violation in violations))

    def test_rejects_table_row_missing_opening_pipe(self):
        content = (
            "| Name | Author | Description | GitHub |\n"
            "|---|---|---|---|\n"
            "| Example | author | Description | [link](https://github.com/example/repo) |\n"
            "Broken | row | description | link\n"
        )
        violations = validate_projects_md(content)
        self.assertTrue(any("missing its opening pipe" in violation for violation in violations))

    def test_rejects_duplicate_project_name(self):
        row = (
            "| [Example](https://example.com) | author | Description | "
            "[link](https://github.com/example/repo) |"
        )
        content = (
            "| Name | Author | Description | GitHub |\n"
            "|---|---|---|---|\n"
            f"{row}\n{row}\n"
        )
        violations = validate_projects_md(content)
        self.assertTrue(any("Duplicate project name" in violation for violation in violations))

    def test_allows_distinct_entries_for_the_same_repository(self):
        content = (
            "| Name | Author | Description | GitHub |\n"
            "|---|---|---|---|\n"
            "| Example | author | Main project | [link](https://github.com/example/repo) |\n"
            "| Example Samples | author | Demo project | [link](https://github.com/example/repo) |\n"
        )
        self.assertEqual(validate_projects_md(content), [])

    def test_rejects_overlong_description(self):
        content = (
            "| Name | Author | Description | GitHub |\n"
            "|---|---|---|---|\n"
            "| Example | author | "
            + ("x" * 241)
            + " | [link](https://github.com/example/repo) |\n"
        )
        violations = validate_projects_md(content)
        self.assertTrue(any("maximum is 240" in violation for violation in violations))


if __name__ == "__main__":
    unittest.main()
