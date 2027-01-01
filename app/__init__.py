import os
from pathlib import Path

from dotenv import load_dotenv
from flask import Flask, jsonify
from werkzeug.exceptions import HTTPException

from .models import db, seed
from .routes import bp


def create_app(test_config=None):
    load_dotenv(Path(__file__).resolve().parent.parent / ".env")
    app = Flask(__name__)
    app.config["SQLALCHEMY_DATABASE_URI"] = os.environ.get(
        "DATABASE_URL", "mysql+pymysql://root:@127.0.0.1:3306/techshop?charset=utf8mb4")
    app.config["API_TOKEN"] = os.environ.get("API_TOKEN", "")
    if test_config:
        app.config.update(test_config)
    if app.config["SQLALCHEMY_DATABASE_URI"].startswith("sqlite"):
        raise RuntimeError("SQLite nem használható.")

    db.init_app(app)
    app.register_blueprint(bp)

    @app.errorhandler(Exception)
    def handle_error(error):
        if isinstance(error, HTTPException):
            return jsonify(error=error.description), error.code
        app.logger.exception(error)
        return jsonify(error="Szerverhiba (fut az adatbázis?)"), 500

    @app.cli.command("init-db")
    def init_db():
        db.create_all()
        seed()
        print("A táblák és a tesztadatok létrehozva.")

    return app
