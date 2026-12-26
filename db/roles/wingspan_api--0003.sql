-- Lets the Lambda's IAM role connect as wingspan_api. The IAM policy (dsql:DbConnect) only permits
-- opening a connection; this decides which database role it gets. The deploy workflow supplies the ARN.
AWS IAM GRANT wingspan_api TO '${api_role_arn}'
