locals {
  name    = "wingspan-companion"
  domain  = "wingspan.ahzborn.com"
  zone_id = data.terraform_remote_state.lz.outputs.route53_ahzborn_com_hosted_zone.id

  dsql_endpoint = "${aws_dsql_cluster.main.identifier}.dsql.${data.aws_region.current.region}.on.aws"

  # Built by scripts/build-lambda.sh, which has to run before plan or validate.
  api_zip_path = "${path.module}/../api/src/WingspanCompanion.Api/bin/WingspanCompanion.Api.zip"

  # Must match the routes in Function.cs. The gateway answers anything else with a 404 itself.
  api_routes = toset([
    "GET /api/goals",
    "GET /api/goals/{id}",
    "GET /api/goal-sets/generate",
    "GET /api/goal-sets/pdf",
    "GET /api/meta",
  ])
}
