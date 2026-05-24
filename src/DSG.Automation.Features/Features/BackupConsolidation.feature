Feature: Backup and File Consolidation
  As a QA engineer on the DSG team
  I want to verify that the backup and consolidation pipeline executes in the correct order
  So that data integrity is maintained and no files are lost during processing

  Background:
    Given the DSG service is running in "DEV" environment

  @smoke @backup
  Scenario: Consolidation runs before backup on a successful processing cycle
    Given a valid set of output files exists in the processing directory
    When the backup manager is triggered
    Then the "Consolidate" step should execute before "TryBackupFile"
    And all consolidated output should be present in the backup directory
    And the original processing directory should be cleared

  @regression @backup
  Scenario: Backup preserves file content integrity after consolidation
    Given a valid set of output files exists in the processing directory
    And the expected checksum for each file is recorded
    When the backup manager is triggered
    Then the backup directory should contain all expected files
    And each backed-up file checksum should match the original

  @regression @backup
  Scenario: Backup handles date-suffixed filenames correctly
    Given the processing directory contains file "output_{CURRENT_DATE}.csv"
    When the backup manager is triggered
    Then the backup directory should contain a file matching today's date pattern
    And the backed-up file should have identical content to the source

  @negative @backup
  Scenario: Backup manager logs a warning when processing directory is empty
    Given the processing directory is empty
    When the backup manager is triggered
    Then no backup operation should be performed
    And a warning should be logged containing "No files found for backup"
