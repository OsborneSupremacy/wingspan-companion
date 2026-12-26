terraform {
  required_version = ">= 1.10"

  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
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
