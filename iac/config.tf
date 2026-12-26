terraform {
  required_version = ">= 1.10"

  required_providers {
    aws = {
      source = "hashicorp/aws"
      # 6.37 added bucket_namespace, which s3.tf uses.
      version = "~> 6.37"
    }
  }

  backend "s3" {
    bucket       = "bro-tfstate"
    key          = "wingspan-companion"
    region       = "us-east-1"
    use_lockfile = true
  }
}

# Everything is in us-east-1, which is also the only region CloudFront takes certificates from.
provider "aws" {
  region = "us-east-1"

  default_tags {
    tags = {
      Environment = "live"
      Application = "wingspan-companion"
      ManagedBy   = "terraform"
    }
  }
}
