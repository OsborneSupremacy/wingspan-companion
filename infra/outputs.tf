# The deploy workflow reads these, so nothing has to be copied into repository variables.

output "dsql_endpoint" {
  value = local.dsql_endpoint
}

output "api_role_arn" {
  value = aws_iam_role.api.arn
}

output "distribution_id" {
  value = aws_cloudfront_distribution.site.id
}

output "site_bucket" {
  value = aws_s3_bucket.site.id
}

output "site_url" {
  value = "https://${local.domain}"
}
