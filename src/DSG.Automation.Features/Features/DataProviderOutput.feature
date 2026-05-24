Feature: Data Provider Output Validation
  As a QA engineer on the DSG team
  I want to verify that each data provider produces correctly structured output files
  So that downstream consumers receive reliable, well-formed data

  Background:
    Given the DSG service is running in "DEV" environment
    And the test output directory is clean

  @smoke @file-provider
  Scenario: FileProvider produces output with correct record count
    Given the "FileProvider" is configured with input file "sample_input.csv"
    When the provider is triggered to process the input
    Then the output file should be created within 30 seconds
    And the output file should contain exactly 10 data records
    And the output file should not contain any empty rows

  @regression @file-provider
  Scenario: FileProvider output filename contains today's date suffix
    Given the "FileProvider" is configured with input file "sample_input.csv"
    And the expected output filename template is "output_{CURRENT_DATE}.csv"
    When the provider is triggered to process the input
    Then the output file matching the date-suffixed filename should exist
    And the output file content should match the expected baseline file

  @regression @file-provider
  Scenario Outline: FileProvider handles multiple input formats correctly
    Given the "FileProvider" is configured with input file "<input_file>"
    When the provider is triggered to process the input
    Then the output file should be created within 30 seconds
    And the output record count should be <expected_records>
    And the output file format should be "<expected_format>"

    Examples:
      | input_file            | expected_records | expected_format |
      | small_input.csv       | 5                | CSV             |
      | medium_input.csv      | 50               | CSV             |
      | pipe_delimited.txt    | 20               | TXT             |

  @regression @api-provider
  Scenario: ApiProvider returns paginated results within timeout
    Given the "ApiProvider" is configured with endpoint "/v1/datasource/records"
    And the request timeout is set to 30 seconds
    When the provider fetches the first page of results
    Then the response status should be 200
    And the response should contain a "data" array
    And the response should contain pagination metadata with "totalCount" field

  @regression @database-provider
  Scenario: DatabaseProvider output matches expected row count from query
    Given the "DatabaseProvider" is configured with query "SELECT * FROM records WHERE status = 'ACTIVE'"
    When the provider is triggered to process the query
    Then the output file should be created within 60 seconds
    And the output file should contain at least 1 data record
    And each row in the output should have the correct number of columns

  @negative @file-provider
  Scenario: FileProvider raises a structured error for missing input file
    Given the "FileProvider" is configured with input file "non_existent_file.csv"
    When the provider is triggered to process the input
    Then the provider should report an error
    And the error message should contain "Input file not found"
    And no output file should be created
