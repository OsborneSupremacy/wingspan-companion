# Holds a copy of the goal catalog, which the deploy workflow can rebuild from the repo at any time.
# That is why there's no deletion protection, and why it uses the AWS-owned key: the data is public,
# and a customer managed key would be the only fixed monthly cost here. Revisit both when Phase 2 adds
# game history and ratings, which won't exist anywhere else.
resource "aws_dsql_cluster" "main" {
  deletion_protection_enabled = false

  tags = {
    Name = local.name
  }
}
