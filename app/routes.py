from functools import wraps

from flask import Blueprint, current_app, jsonify, render_template, request, send_from_directory

from . import services

bp = Blueprint("products", __name__)


def auth(view):
    @wraps(view)
    def wrapped(*args, **kwargs):
        token = current_app.config["API_TOKEN"]
        if not token:
            return jsonify(error="Az API_TOKEN nincs beállítva."), 503
        if request.headers.get("Authorization") != f"Bearer {token}":
            return jsonify(error="Hibás vagy hiányzó token"), 401
        return view(*args, **kwargs)
    return wrapped


@bp.errorhandler(ValueError)
def bad_request(e):
    return jsonify(error=str(e)), 400


@bp.errorhandler(LookupError)
def not_found(e):
    return jsonify(error=str(e)), 404


@bp.get("/auth")
@auth
def verify_token():
    return jsonify(authenticated=True)


@bp.get("/top10")
def top10():
    return jsonify(services.top10())


@bp.get("/api/products")
def list_products():
    return jsonify(services.list_products())


@bp.get("/api/products/<int:product_id>")
def get_product(product_id):
    return jsonify(services.get_product(product_id).to_dict())


@bp.post("/api/products")
@auth
def create_product():
    return jsonify(services.create_product(request.get_json(silent=True))), 201


@bp.put("/api/products/<int:product_id>")
@auth
def update_product(product_id):
    return jsonify(services.update_product(product_id, request.get_json(silent=True)))


@bp.delete("/api/products/<int:product_id>")
@auth
def delete_product(product_id):
    services.delete_product(product_id)
    return "", 204


@bp.get("/docs")
def docs():
    return render_template("docs.html")


@bp.get("/openapi.yaml")
def openapi():
    return send_from_directory(bp.root_path, "openapi.yaml")
