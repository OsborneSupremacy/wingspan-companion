resource "aws_cloudwatch_log_group" "api" {
  name              = "/aws/lambda/${local.name}-api"
  retention_in_days = 30
}

resource "aws_lambda_function" "api" {
  function_name = "${local.name}-api"
  description   = "Serves the Wingspan Companion API"
  handler       = "WingspanCompanion.Api::WingspanCompanion.Api.Function::HandleAsync"
  runtime       = "dotnet10"
  architectures = ["arm64"]

  # CPU scales with memory, and cold starts and PDFs need the CPU.
  memory_size = 1024

  # Below the gateway's limit, so the function always gives up first.
  timeout = 20

  filename         = local.api_zip_path
  source_code_hash = filebase64sha256(local.api_zip_path)
  role             = aws_iam_role.api.arn

  environment {
    variables = {
      DSQL_ENDPOINT = local.dsql_endpoint
    }
  }

  depends_on = [aws_cloudwatch_log_group.api]
}

# db/roles/wingspan_api--0003.sql grants database access to this role by name, through the deploy
# workflow. Renaming it needs a new changeset.
resource "aws_iam_role" "api" {
  name               = "${local.name}-api"
  assume_role_policy = data.aws_iam_policy_document.lambda_assume_role.json
}

data "aws_iam_policy_document" "lambda_assume_role" {
  statement {
    actions = ["sts:AssumeRole"]

    principals {
      type        = "Service"
      identifiers = ["lambda.amazonaws.com"]
    }
  }
}

resource "aws_iam_role_policy" "api" {
  name   = "${local.name}-api"
  role   = aws_iam_role.api.id
  policy = data.aws_iam_policy_document.api.json
}

data "aws_iam_policy_document" "api" {
  statement {
    sid       = "WriteLogs"
    actions   = ["logs:CreateLogStream", "logs:PutLogEvents"]
    resources = ["${aws_cloudwatch_log_group.api.arn}:*"]
  }

  # Connecting only. The database decides which role this may connect as.
  statement {
    sid       = "ConnectToDsql"
    actions   = ["dsql:DbConnect"]
    resources = [aws_dsql_cluster.main.arn]
  }
}
