data "aws_caller_identity" "current" {}

data "aws_region" "current" {}

# The landing zone (ahzborn-aws) owns the ahzborn.com hosted zone. This configuration only reads its
# state, and adds its own records to the zone.
data "terraform_remote_state" "lz" {
  backend = "s3"

  config = {
    bucket       = "bro-tfstate"
    key          = "lz"
    region       = "us-east-1"
    use_lockfile = true
  }
}
